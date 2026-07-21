using AutoMapper;
using LinkUpPro.Core.Application.DTOs.Battleship;
using LinkUpPro.Core.Application.Interfaces;
using LinkUpPro.Core.Domain.Entities;
using LinkUpPro.Core.Domain.Interfaces;
using LinkUpPro.Core.Domain.Enums;
using LinkUpPro.Core.Application.Common;
using LinkUpPro.Core.Application.ViewModels.Battleship;

namespace LinkUpPro.Core.Application.Services
{
    public class BattleshipService : GenericService<MatchDto, BattleshipMatch, int>, IBattleshipService
    {
        private readonly IBattleshipRepository _battleshipRepository;
        private readonly IFriendshipRepository _friendshipRepository;
        private readonly IGenericRepository<MatchShip, int> _shipRepository;
        private readonly IGenericRepository<MatchAttack, int> _attackRepository;

        public BattleshipService(
            IBattleshipRepository battleshipRepository,
            IFriendshipRepository friendshipRepository,
            IGenericRepository<MatchShip, int> shipRepository,
            IGenericRepository<MatchAttack, int> attackRepository,
            IMapper mapper) : base(battleshipRepository, mapper)
        {
            _battleshipRepository = battleshipRepository;
            _friendshipRepository = friendshipRepository;
            _shipRepository = shipRepository;
            _attackRepository = attackRepository;
        }

        public async Task CheckAndProcessTimeoutsAsync(string userId)
        {
            // Cargar partidas activas para verificar expiraciones por inactividad de 48 horas
            var activeMatches = await _battleshipRepository.GetActiveMatchesForUserAsync(userId);
            foreach (var match in activeMatches)
            {
                if (match.State == MatchState.Playing && match.LastTurnDate.HasValue)
                {
                    var hoursPassed = (DateTime.UtcNow - match.LastTurnDate.Value).TotalHours;
                    if (hoursPassed >= 48)
                    {
                        // Finalizar partida por inactividad
                        match.State = MatchState.Finished;
                        match.FinishedAt = DateTime.UtcNow;
                        
                        // El ganador es el oponente del jugador actual con el turno
                        string currentTurnPlayer = match.CurrentTurnUserId ?? match.Player1Id;
                        match.WinnerId = (currentTurnPlayer == match.Player1Id) ? match.Player2Id : match.Player1Id;
                        match.WinnerReason = WinnerReason.Abandonment;

                        await _battleshipRepository.UpdateAsync(match, match.Id);
                    }
                }
            }
        }

        public async Task<Result<List<MatchDto>>> GetActiveMatchesForUserAsync(string userId)
        {
            await CheckAndProcessTimeoutsAsync(userId);

            var matches = await _battleshipRepository.GetActiveMatchesForUserAsync(userId);
            var dtos = _mapper.Map<List<MatchDto>>(matches);
            return Result<List<MatchDto>>.Success(dtos);
        }

        public async Task<Result<List<MatchDto>>> GetMatchHistoryForUserAsync(string userId)
        {
            await CheckAndProcessTimeoutsAsync(userId);

            var matches = await _battleshipRepository.GetMatchHistoryForUserAsync(userId);
            var dtos = _mapper.Map<List<MatchDto>>(matches);
            return Result<List<MatchDto>>.Success(dtos);
        }

        public async Task<Result<MatchDto>> GetMatchDetailsAsync(int matchId, string userId)
        {
            await CheckAndProcessTimeoutsAsync(userId);

            var match = await _battleshipRepository.GetMatchDetailsAsync(matchId);
            if (match == null)
            {
                return Result<MatchDto>.Failure("La partida no existe.");
            }

            if (match.Player1Id != userId && match.Player2Id != userId)
            {
                return Result<MatchDto>.Failure("No posee permisos para ingresar a esta partida.");
            }

            var dto = _mapper.Map<MatchDto>(match);
            return Result<MatchDto>.Success(dto);
        }

        public async Task<Result<MatchDto>> CreateMatchAsync(string creatorUserId, string opponentUserId)
        {
            // Validar amistad activa
            var areFriends = await _friendshipRepository.AreFriendsAsync(creatorUserId, opponentUserId);
            if (!areFriends)
            {
                return Result<MatchDto>.Failure("Debe tener una relación de amistad activa para iniciar una partida.");
            }

            // Exclusion de partidas duplicadas activas
            var hasActive = await _battleshipRepository.HasActiveMatchBetweenUsersAsync(creatorUserId, opponentUserId);
            if (hasActive)
            {
                return Result<MatchDto>.Failure("Ya existe una partida activa en curso con este amigo.");
            }

            var newMatch = new BattleshipMatch
            {
                Player1Id = creatorUserId,
                Player2Id = opponentUserId,
                State = MatchState.Configuring,
                CreatedAt = DateTime.UtcNow
            };

            await _battleshipRepository.AddAsync(newMatch);

            // Recargar con relaciones para DTO completo
            var matchDetails = await _battleshipRepository.GetMatchDetailsAsync(newMatch.Id);
            var dto = _mapper.Map<MatchDto>(matchDetails);
            return Result<MatchDto>.Success(dto);
        }

        public async Task<Result<MatchShipDto>> PositionShipAsync(
            int matchId, string userId, ShipType shipType, int originRow, int originCol, ShipDirection direction)
        {
            var match = await _battleshipRepository.GetMatchDetailsAsync(matchId);
            if (match == null || match.State == MatchState.Finished)
            {
                return Result<MatchShipDto>.Failure("La partida no es válida o ya ha finalizado.");
            }

            if (match.Player1Id != userId && match.Player2Id != userId)
            {
                return Result<MatchShipDto>.Failure("No tiene permisos para modificar esta partida.");
            }

            // Validar si ya coloco este barco
            if (match.Ships.Any(s => s.PlayerId == userId && s.ShipType == shipType))
            {
                return Result<MatchShipDto>.Failure("Este barco ya ha sido posicionado.");
            }

            // Obtener largo del barco
            int length = GetShipLength(shipType);
            if (length == 0)
            {
                return Result<MatchShipDto>.Failure("Tipo de barco no válido.");
            }

            // Obtener celdas ocupadas
            var newShipCells = GetShipCells(originRow, originCol, direction, length);

            // Validar limites del tablero 12x12
            if (newShipCells.Any(c => c.Row < 1 || c.Row > 12 || c.Col < 1 || c.Col > 12))
            {
                return Result<MatchShipDto>.Failure("La combinación actual no es válida (el barco excede los límites del tablero).");
            }

            // Validar superposicion / colision con barcos previos
            var existingShips = match.Ships.Where(s => s.PlayerId == userId).ToList();
            foreach (var ship in existingShips)
            {
                var existingCells = GetShipCells(ship.OriginRow, ship.OriginCol, ship.Direction, GetShipLength(ship.ShipType));
                if (newShipCells.Any(nc => existingCells.Any(ec => ec.Row == nc.Row && ec.Col == nc.Col)))
                {
                    return Result<MatchShipDto>.Failure("Debe cambiar la celda seleccionada o la dirección, ya que con la combinación actual el barco quedaría posicionado encima de otro barco.");
                }
            }

            // Registrar posicionamiento
            var newShip = new MatchShip
            {
                MatchId = matchId,
                PlayerId = userId,
                ShipType = shipType,
                OriginRow = originRow,
                OriginCol = originCol,
                Direction = direction
            };

            await _shipRepository.AddAsync(newShip);

            // Comprobar si ambos terminaron de configurar sus 5 barcos
            var player1ShipsCount = match.Ships.Count(s => s.PlayerId == match.Player1Id) + (userId == match.Player1Id ? 1 : 0);
            var player2ShipsCount = match.Ships.Count(s => s.PlayerId == match.Player2Id) + (userId == match.Player2Id ? 1 : 0);

            if (player1ShipsCount == 5 && player2ShipsCount == 5)
            {
                match.State = MatchState.Playing;
                match.CurrentTurnUserId = match.Player1Id; // Inicia el creador
                match.LastTurnDate = DateTime.UtcNow;
                await _battleshipRepository.UpdateAsync(match, match.Id);
            }

            var dto = _mapper.Map<MatchShipDto>(newShip);
            return Result<MatchShipDto>.Success(dto);
        }

        public async Task<Result<MatchAttackDto>> AttackCellAsync(int matchId, string userId, int row, int col)
        {
            await CheckAndProcessTimeoutsAsync(userId);

            var match = await _battleshipRepository.GetMatchDetailsAsync(matchId);
            if (match == null || match.State != MatchState.Playing)
            {
                return Result<MatchAttackDto>.Failure("La partida no está activa para juego.");
            }

            if (match.Player1Id != userId && match.Player2Id != userId)
            {
                return Result<MatchAttackDto>.Failure("No tiene permisos en esta partida.");
            }

            // Validar turno
            if (match.CurrentTurnUserId != userId)
            {
                return Result<MatchAttackDto>.Failure("No es su turno de atacar.");
            }

            // Validar limites
            if (row < 1 || row > 12 || col < 1 || col > 12)
            {
                return Result<MatchAttackDto>.Failure("Coordenadas de ataque inválidas.");
            }

            // Validar si la celda ya fue atacada por este jugador
            if (match.Attacks.Any(a => a.AttackerId == userId && a.TargetRow == row && a.TargetCol == col))
            {
                return Result<MatchAttackDto>.Failure("Esta celda ya ha sido atacada anteriormente.");
            }

            // Identificar oponente y verificar acierto (Hit)
            string opponentId = (userId == match.Player1Id) ? match.Player2Id : match.Player1Id;
            var opponentShips = match.Ships.Where(s => s.PlayerId == opponentId).ToList();
            
            bool isHit = false;
            foreach (var ship in opponentShips)
            {
                var shipCells = GetShipCells(ship.OriginRow, ship.OriginCol, ship.Direction, GetShipLength(ship.ShipType));
                if (shipCells.Any(c => c.Row == row && c.Col == col))
                {
                    isHit = true;
                    break;
                }
            }

            // Registrar ataque
            var attack = new MatchAttack
            {
                MatchId = matchId,
                AttackerId = userId,
                TargetRow = row,
                TargetCol = col,
                IsHit = isHit,
                CreatedAt = DateTime.UtcNow
            };

            await _attackRepository.AddAsync(attack);

            // Validar condicion de victoria
            // Obtener todas las celdas ocupadas por barcos del oponente
            var opponentOccupiedCells = new List<(int Row, int Col)>();
            foreach (var ship in opponentShips)
            {
                opponentOccupiedCells.AddRange(GetShipCells(ship.OriginRow, ship.OriginCol, ship.Direction, GetShipLength(ship.ShipType)));
            }

            // Todos los ataques del usuario logueado en esta partida que fueron aciertos
            var userSuccessfulAttacks = match.Attacks
                .Where(a => a.AttackerId == userId && a.IsHit)
                .Select(a => (a.TargetRow, a.TargetCol))
                .ToList();
            
            // Agregar el ataque actual si fue acierto
            if (isHit)
            {
                userSuccessfulAttacks.Add((row, col));
            }

            bool victory = opponentOccupiedCells.All(oc => userSuccessfulAttacks.Any(ua => ua.TargetRow == oc.Row && ua.TargetCol == oc.Col));

            if (victory)
            {
                match.State = MatchState.Finished;
                match.FinishedAt = DateTime.UtcNow;
                match.WinnerId = userId;
                match.WinnerReason = WinnerReason.Victory;
            }
            else
            {
                // Cambiar turno
                match.CurrentTurnUserId = opponentId;
                match.LastTurnDate = DateTime.UtcNow;
            }

            await _battleshipRepository.UpdateAsync(match, match.Id);

            var dto = _mapper.Map<MatchAttackDto>(attack);
            return Result<MatchAttackDto>.Success(dto);
        }

        public async Task<Result<bool>> SurrenderMatchAsync(int matchId, string userId)
        {
            var match = await _battleshipRepository.GetMatchDetailsAsync(matchId);
            if (match == null || match.State == MatchState.Finished)
            {
                return Result<bool>.Failure("La partida ya no está activa.");
            }

            if (match.Player1Id != userId && match.Player2Id != userId)
            {
                return Result<bool>.Failure("No posee permisos en esta partida.");
            }

            match.State = MatchState.Finished;
            match.FinishedAt = DateTime.UtcNow;
            match.WinnerId = (userId == match.Player1Id) ? match.Player2Id : match.Player1Id;
            match.WinnerReason = WinnerReason.Surrender;

            await _battleshipRepository.UpdateAsync(match, match.Id);
            return Result<bool>.Success(true);
        }

        public async Task<Result<SetupBoardViewModel>> GetSetupBoardViewModelAsync(int matchId, string userId)
        {
            var match = await _battleshipRepository.GetMatchDetailsAsync(matchId);
            if (match == null) return Result<SetupBoardViewModel>.Failure("La partida no existe.");
            if (match.Player1Id != userId && match.Player2Id != userId) return Result<SetupBoardViewModel>.Failure("No posee permisos para esta partida.");

            var myShips = match.Ships.Where(s => s.PlayerId == userId).ToList();
            var opponentShips = match.Ships.Where(s => s.PlayerId != userId).ToList();

            var viewModel = new SetupBoardViewModel
            {
                MatchId = match.Id,
                WaitingForOpponent = myShips.Count == 5 && opponentShips.Count < 5,
                HasPatrolBoat = myShips.Any(s => s.ShipType == ShipType.PatrolBoat),
                HasSubmarine = myShips.Any(s => s.ShipType == ShipType.Submarine),
                HasDestroyer = myShips.Any(s => s.ShipType == ShipType.Destroyer),
                HasBattleship = myShips.Any(s => s.ShipType == ShipType.Battleship),
                HasCarrier = myShips.Any(s => s.ShipType == ShipType.Carrier)
            };

            // Rellenar matriz OwnBoard
            foreach (var ship in myShips)
            {
                var cells = GetShipCells(ship.OriginRow, ship.OriginCol, ship.Direction, GetShipLength(ship.ShipType));
                foreach (var cell in cells)
                {
                    if (cell.Row >= 1 && cell.Row <= 12 && cell.Col >= 1 && cell.Col <= 12)
                    {
                        viewModel.OwnBoard[cell.Row, cell.Col] = true;
                    }
                }
            }

            return Result<SetupBoardViewModel>.Success(viewModel);
        }

        public async Task<Result<PlayViewModel>> GetPlayViewModelAsync(int matchId, string userId)
        {
            await CheckAndProcessTimeoutsAsync(userId);
            var match = await _battleshipRepository.GetMatchDetailsAsync(matchId);
            if (match == null) return Result<PlayViewModel>.Failure("La partida no existe.");
            if (match.Player1Id != userId && match.Player2Id != userId) return Result<PlayViewModel>.Failure("No posee permisos para esta partida.");

            var isPlayer1 = match.Player1Id == userId;
            var opponent = isPlayer1 ? match.Player2 : match.Player1;

            var viewModel = new PlayViewModel
            {
                MatchId = match.Id,
                OpponentName = $"{opponent.FirstName} {opponent.LastName}",
                OpponentUsername = opponent.UserName ?? string.Empty,
                IsMyTurn = match.CurrentTurnUserId == userId
            };

            // Calcular tableros
            // 1. Tablero de Ataques: Disparos hechos por nosotros contra el oponente
            var ourAttacks = match.Attacks.Where(a => a.AttackerId == userId).ToList();
            foreach (var a in ourAttacks)
            {
                if (a.TargetRow >= 1 && a.TargetRow <= 12 && a.TargetCol >= 1 && a.TargetCol <= 12)
                {
                    viewModel.AttackBoard[a.TargetRow, a.TargetCol] = a.IsHit ? 'H' : 'M';
                }
            }

            // 2. Mi Tablero: Mis barcos y disparos que me ha hecho el oponente
            var myShips = match.Ships.Where(s => s.PlayerId == userId).ToList();
            var opponentId = isPlayer1 ? match.Player2Id : match.Player1Id;
            var opponentAttacks = match.Attacks.Where(a => a.AttackerId == opponentId).ToList();

            // Dibujar barcos propios
            foreach (var ship in myShips)
            {
                var cells = GetShipCells(ship.OriginRow, ship.OriginCol, ship.Direction, GetShipLength(ship.ShipType));
                foreach (var cell in cells)
                {
                    if (cell.Row >= 1 && cell.Row <= 12 && cell.Col >= 1 && cell.Col <= 12)
                    {
                        viewModel.OwnBoard[cell.Row, cell.Col] = 'S'; // Ship intact
                    }
                }
            }

            // Superponer ataques recibidos
            foreach (var a in opponentAttacks)
            {
                if (a.TargetRow >= 1 && a.TargetRow <= 12 && a.TargetCol >= 1 && a.TargetCol <= 12)
                {
                    if (viewModel.OwnBoard[a.TargetRow, a.TargetCol] == 'S')
                    {
                        viewModel.OwnBoard[a.TargetRow, a.TargetCol] = 'H'; // Ship Hit
                    }
                    else
                    {
                        viewModel.OwnBoard[a.TargetRow, a.TargetCol] = 'M'; // Miss in water
                    }
                }
            }

            return Result<PlayViewModel>.Success(viewModel);
        }

        public async Task<Result<MatchDetailsViewModel>> GetMatchDetailsViewModelAsync(int matchId, string userId)
        {
            var match = await _battleshipRepository.GetMatchDetailsAsync(matchId);
            if (match == null) return Result<MatchDetailsViewModel>.Failure("La partida no existe.");
            if (match.Player1Id != userId && match.Player2Id != userId) return Result<MatchDetailsViewModel>.Failure("No posee permisos para esta partida.");

            var isPlayer1 = match.Player1Id == userId;
            var opponent = isPlayer1 ? match.Player2 : match.Player1;
            var isWinner = match.WinnerId == userId;

            var viewModel = new MatchDetailsViewModel
            {
                MatchId = match.Id,
                OpponentName = $"{opponent.FirstName} {opponent.LastName}",
                OpponentUsername = opponent.UserName ?? string.Empty,
                WinnerDisplay = isWinner ? "Yo" : $"@{match.Winner?.UserName}",
                OutcomeText = isWinner ? "Victoria" : "Derrota",
                OutcomeClass = isWinner ? "bg-emerald-50 text-emerald-700 border border-emerald-100" : "bg-rose-50 text-rose-700 border border-rose-100",
                ReasonText = match.WinnerReason switch
                {
                    WinnerReason.Victory => "Victoria militar",
                    WinnerReason.Surrender => "Rendición",
                    WinnerReason.Abandonment => "Inactividad (48 horas)",
                    _ => "Finalizada"
                },
                DurationHours = match.FinishedAt.HasValue ? Math.Max(0, (int)Math.Floor((match.FinishedAt.Value - match.CreatedAt).TotalHours)) : 0
            };

            // 1. Tablero de Ataque Propio (Disparos a oponente)
            var ourAttacks = match.Attacks.Where(a => a.AttackerId == userId).ToList();
            foreach (var a in ourAttacks)
            {
                if (a.TargetRow >= 1 && a.TargetRow <= 12 && a.TargetCol >= 1 && a.TargetCol <= 12)
                {
                    viewModel.AttackBoard[a.TargetRow, a.TargetCol] = a.IsHit ? 'H' : 'M';
                }
            }

            // 2. Tablero de Ataques del Rival (Disparos recibidos)
            var opponentId = isPlayer1 ? match.Player2Id : match.Player1Id;
            var opponentAttacks = match.Attacks.Where(a => a.AttackerId == opponentId).ToList();
            foreach (var a in opponentAttacks)
            {
                if (a.TargetRow >= 1 && a.TargetRow <= 12 && a.TargetCol >= 1 && a.TargetCol <= 12)
                {
                    viewModel.OpponentAttacksBoard[a.TargetRow, a.TargetCol] = a.IsHit ? 'H' : 'M';
                }
            }

            // 3. Mi Posicionamiento Original
            var myShips = match.Ships.Where(s => s.PlayerId == userId).ToList();
            foreach (var ship in myShips)
            {
                var cells = GetShipCells(ship.OriginRow, ship.OriginCol, ship.Direction, GetShipLength(ship.ShipType));
                foreach (var cell in cells)
                {
                    if (cell.Row >= 1 && cell.Row <= 12 && cell.Col >= 1 && cell.Col <= 12)
                    {
                        viewModel.OwnShipsBoard[cell.Row, cell.Col] = true;
                    }
                }
            }

            return Result<MatchDetailsViewModel>.Success(viewModel);
        }

        // Helpers de calculo de barcos
        private int GetShipLength(ShipType shipType)
        {
            return shipType switch
            {
                ShipType.PatrolBoat => 2,
                ShipType.Submarine => 3,
                ShipType.Destroyer => 3,
                ShipType.Battleship => 4,
                ShipType.Carrier => 5,
                _ => 0
            };
        }

        private List<(int Row, int Col)> GetShipCells(int row, int col, ShipDirection direction, int length)
        {
            var cells = new List<(int Row, int Col)>();
            for (int i = 0; i < length; i++)
            {
                int r = row;
                int c = col;
                switch (direction)
                {
                    case ShipDirection.Up: r -= i; break;
                    case ShipDirection.Down: r += i; break;
                    case ShipDirection.Left: c -= i; break;
                    case ShipDirection.Right: c += i; break;
                }
                cells.Add((r, c));
            }
            return cells;
        }
    }
}
