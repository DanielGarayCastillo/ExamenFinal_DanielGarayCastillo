// plantas.js - Funciones JavaScript para el módulo de plantas
(function () {
    'use strict';

    // Función para inicializar los controles
    function initControles() {
        // Confirmación para eliminación
        var deleteButtons = document.querySelectorAll('.js-delete-confirm');
        deleteButtons.forEach(function (button) {
            button.addEventListener('click', function (e) {
                if (!confirm('¿Está seguro de que desea eliminar este elemento?')) {
                    e.preventDefault();
                }
            });
        });

        // Validación de formularios
        var forms = document.querySelectorAll('.js-validate-form');
        forms.forEach(function (form) {
            form.addEventListener('submit', function (e) {
                var isValid = true;
                var requiredFields = form.querySelectorAll('[required]');

                requiredFields.forEach(function (field) {
                    if (!field.value.trim()) {
                        isValid = false;
                        field.classList.add('error');

                        // Mostrar mensaje de error
                        var errorMsg = document.createElement('div');
                        errorMsg.className = 'field-error';
                        errorMsg.textContent = 'Este campo es obligatorio';

                        // Insertar después del campo
                        if (field.nextSibling) {
                            field.parentNode.insertBefore(errorMsg, field.nextSibling);
                        } else {
                            field.parentNode.appendChild(errorMsg);
                        }
                    } else {
                        field.classList.remove('error');
                        // Eliminar mensajes de error existentes
                        var errorMessages = field.parentNode.querySelectorAll('.field-error');
                        errorMessages.forEach(function (msg) {
                            msg.remove();
                        });
                    }
                });

                if (!isValid) {
                    e.preventDefault();
                }
            });
        });

        // Limpiar errores al escribir
        var inputs = document.querySelectorAll('.form-control');
        inputs.forEach(function (input) {
            input.addEventListener('input', function () {
                if (this.classList.contains('error')) {
                    this.classList.remove('error');
                    // Eliminar mensajes de error existentes
                    var errorMessages = this.parentNode.querySelectorAll('.field-error');
                    errorMessages.forEach(function (msg) {
                        msg.remove();
                    });
                }
            });
        });
    }

    // Soporte para UpdatePanel de ASP.NET
    if (typeof Sys !== 'undefined' && Sys.WebForms && Sys.WebForms.PageRequestManager) {
        var prm = Sys.WebForms.PageRequestManager.getInstance();
        prm.add_endRequest(function () {
            // Re-inicializar controles después de un postback parcial
            initControles();
        });
    }

    // Inicializar cuando el DOM esté listo
    if (document.readyState === 'loading') {
        document.addEventListener('DOMContentLoaded', initControles);
    } else {
        initControles();
    }
})();