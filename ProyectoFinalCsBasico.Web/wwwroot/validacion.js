// Complementa la validación HTML con los mensajes de las DataAnnotations.
for (const campo of document.querySelectorAll('input[data-val], select[data-val], textarea[data-val]')) {
    function validar() {
        campo.setCustomValidity('');
        const datos = campo.dataset;
        const valor = campo.value.trim();
        let mensaje = '';
        if (!valor && (campo.required || datos.valRequired)) {
            mensaje = datos.valRequired || 'Complete este campo.';
        } else if (valor && datos.valPhone && !/^\+?[\d\s().-]*\d[\d\s().-]*$/.test(valor)) {
            mensaje = datos.valPhone;
        } else if (campo.validity.typeMismatch) {
            mensaje = datos.valEmail || 'Ingrese un valor válido.';
        } else if (campo.validity.rangeUnderflow || campo.validity.rangeOverflow) {
            mensaje = datos.valRange || 'Valor fuera del rango permitido.';
        } else if (campo.validity.stepMismatch) {
            mensaje = 'Revise los decimales de este valor.';
        }
        campo.setCustomValidity(mensaje);
        const aviso = campo.form?.querySelector('[data-valmsg-for="' + campo.name + '"]');
        if (aviso) aviso.textContent = mensaje;
    }
    campo.addEventListener('input', validar);
    campo.addEventListener('invalid', validar);
    campo.form?.addEventListener('submit', evento => {
        validar();
        if (!campo.validity.valid) {
            evento.preventDefault();
            campo.reportValidity();
        }
    });
}
