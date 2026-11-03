window.imagePreview = {
    preview: function (inputElement, imgElement) {
        // Ищем настоящий <input type="file">, даже если пришла обертка
        let realInput = inputElement;
        if (inputElement && inputElement.tagName !== 'INPUT') {
            realInput = inputElement.querySelector('input[type="file"]');
        }

        if (!realInput || !realInput.files || !realInput.files[0]) {
            console.warn("Файл не найден в JS", inputElement);
            return; 
        }

        const file = realInput.files[0];
        if (!file.type.startsWith('image/')) return;

        if (imgElement.dataset.objectUrl) {
            URL.revokeObjectURL(imgElement.dataset.objectUrl);
        }

        const url = URL.createObjectURL(file);
        imgElement.dataset.objectUrl = url;
        imgElement.src = url;
    },

    showBytes: function (imgElement, bytes, contentType) {
        console.log("JS: Получен вызов showBytes! Байт:", bytes ? bytes.length : 0);
        
        if (!imgElement) {
            console.error("JS: Элемент img не найден!");
            return;
        }

        try {
            // Очищаем старый URL
            if (imgElement.dataset.objectUrl) {
                URL.revokeObjectURL(imgElement.dataset.objectUrl);
            }

            // Создаем Blob. Важно: Blob принимает массив, поэтому оборачиваем в []
            const blob = new Blob([bytes], { type: contentType });
            const url = URL.createObjectURL(blob);

            imgElement.dataset.objectUrl = url;
            imgElement.src = url;
            
            console.log("JS: Картинка успешно установлена! URL:", url);
        } catch (error) {
            console.error("JS: Ошибка при создании картинки:", error);
        }
    },


    clear: function (imgElement) {
        if (imgElement && imgElement.dataset.objectUrl) {
            URL.revokeObjectURL(imgElement.dataset.objectUrl);
            delete imgElement.dataset.objectUrl;
            imgElement.removeAttribute('src');
        }
    }
};