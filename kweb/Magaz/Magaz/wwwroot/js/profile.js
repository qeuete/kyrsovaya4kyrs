document.addEventListener('DOMContentLoaded', function () {
    const tabData = document.getElementById('tabData');
    const tabAddresses = document.getElementById('tabAddresses');
    const dataContent = document.getElementById('dataTabContent');
    const addressesContent = document.getElementById('addressesTabContent');
    const addAddressBtn = document.getElementById('addAddressBtn');
    const newAddressForm = document.getElementById('newAddressForm');
    const addressForm = document.getElementById('addressForm');
    const cancelAddressBtn = document.getElementById('cancelAddressForm');
    const addressesList = document.getElementById('addressesList');

    // Вкладки
    tabData.addEventListener('click', (e) => {
        e.preventDefault();
        tabData.classList.add('active');
        tabAddresses.classList.remove('active');
        dataContent.classList.add('active');
        addressesContent.classList.remove('active');
    });

    tabAddresses.addEventListener('click', (e) => {
        e.preventDefault();
        tabAddresses.classList.add('active');
        tabData.classList.remove('active');
        addressesContent.classList.add('active');
        dataContent.classList.remove('active');
    });

    // Показ формы добавления
    addAddressBtn.addEventListener('click', () => {
        addressForm.reset();
        document.getElementById('IdAddress').value = 0;
        newAddressForm.style.display = 'block';
    });

    // Закрыть форму
    cancelAddressBtn.addEventListener('click', () => {
        newAddressForm.style.display = 'none';
    });

    // Делегирование кнопок редактирования и удаления
    addressesList.addEventListener('click', function (e) {
        const card = e.target.closest('.address-card');
        if (!card) return;
        const id = card.dataset.id;

        // Удаление
        if (e.target.closest('.btn-delete')) {
            if (!confirm('Удалить адрес?')) return;
            window.location.href = `/Profile/DeleteAddress?id=${id}`; // редирект для удаления
        }

        // Редактирование
        if (e.target.closest('.btn-edit')) {
            document.getElementById('IdAddress').value = card.dataset.id;
            document.getElementById('City').value = card.dataset.city;
            document.getElementById('Street').value = card.dataset.street;
            document.getElementById('House').value = card.dataset.house;
            document.getElementById('Apartament').value = card.dataset.apartament || '';
            document.getElementById('CourierComment').value = card.dataset.comment || '';
            newAddressForm.style.display = 'block';
        }


    });
});
