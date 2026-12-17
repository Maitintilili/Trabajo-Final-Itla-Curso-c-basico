(() => {
    const phonePattern = /^(?=(?:.*\d){7,15})\+?[\d\s().-]+$/;

    function validateField(field) {
        field.setCustomValidity('');
        const value = field.value.trim();
        const attributes = field.dataset;
        const configuredMaxLength = Number(attributes.valLengthMax);
        const maxLength = field.maxLength >= 0 ? field.maxLength : configuredMaxLength;

        if ((field.required || attributes.valRequired) && value.length === 0) {
            field.setCustomValidity(attributes.valRequired || 'Este campo es obligatorio.');
        } else if (value.length > 0 && Number.isFinite(maxLength) && maxLength >= 0 && value.length > maxLength) {
            field.setCustomValidity(attributes.valLength || `Escribe como máximo ${maxLength} caracteres.`);
        } else if (value.length > 0 && field.type === 'email' && !field.validity.valid) {
            field.setCustomValidity(attributes.valEmail || 'Escribe un correo electrónico válido.');
        } else if (value.length > 0 && field.type === 'tel' && !phonePattern.test(value)) {
            field.setCustomValidity(attributes.valPhone || 'Escribe un teléfono válido.');
        } else if (value.length > 0 && field.type === 'number') {
            const number = Number(value);
            const minimum = field.min !== '' ? Number(field.min) : Number(attributes.valRangeMin);
            const maximum = field.max !== '' ? Number(field.max) : Number(attributes.valRangeMax);
            if (Number.isFinite(minimum) && number < minimum)
                field.setCustomValidity(attributes.valRange || `El valor debe ser al menos ${minimum}.`);
            else if (Number.isFinite(maximum) && number > maximum)
                field.setCustomValidity(attributes.valRange || `El valor no puede superar ${maximum}.`);
        }
    }

    document.querySelectorAll('form').forEach(form => {
        const fields = form.querySelectorAll('[data-val="true"], [required], [type="email"], [type="tel"]');
        fields.forEach(field => {
            field.addEventListener('input', () => validateField(field));
            field.addEventListener('change', () => validateField(field));
        });
        form.addEventListener('submit', event => {
            fields.forEach(validateField);
            if (!form.checkValidity()) {
                event.preventDefault();
                form.reportValidity();
            }
        });
    });
})();
