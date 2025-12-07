document.addEventListener('DOMContentLoaded', () => {

    const addressSelect = document.getElementById('address-select');
    const newAddressFields = document.getElementById('new-address-fields');

    // عند تغيير العنوان المختار
    addressSelect.addEventListener('change', function () {
        if (this.value === "0") {
            // اختار New Address
            newAddressFields.style.display = "grid";
            toggleRequired(true);
            clearNewAddressFields();
        }
        else {
            // اختار Saved Address
            newAddressFields.style.display = "none";
            toggleRequired(false);
        }
    });

    function toggleRequired(required) {
        const ids = ["address-line1", "city", "state-country", "zip-code"];
        ids.forEach(id => {
            const el = document.getElementById(id);
            if (!el) return;
            if (required) el.setAttribute("required", "");
            else el.removeAttribute("required");
        });
    }

    function clearNewAddressFields() {
        document.getElementById('address-line1').value = "";
        document.getElementById('city').value = "";
        document.getElementById('state-country').value = "";
        document.getElementById('zip-code').value = "";
    }

});