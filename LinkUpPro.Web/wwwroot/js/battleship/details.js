$(document).ready(function () {
    $('.tab-btn').on('click', function () {
        const targetTabId = $(this).data('tab-target');

        // Ocultar todos los contenedores de pestañas
        $('.tab-content').addClass('hidden');

        // Mostrar el contenedor de la pestaña seleccionada
        $('#' + targetTabId).removeClass('hidden');

        // Quitar estilos activos de todos los botones de pestaña
        $('.tab-btn')
            .removeClass('bg-white text-slate-900 shadow-xs')
            .addClass('text-slate-600 hover:text-slate-900');

        // Aplicar estilos activos al boton pulsado
        $(this)
            .removeClass('text-slate-600 hover:text-slate-900')
            .addClass('bg-white text-slate-900 shadow-xs');
    });
});
