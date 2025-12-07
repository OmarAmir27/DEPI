function enableEditing() {
    const fullName = document.querySelector('[name="AccountViewModel.FullName"]');
    const phone = document.querySelector('[name="AccountViewModel.PhoneNumber"]');
    const editBtn = document.getElementById("editBtn");
    const saveBtn = document.getElementById("saveBtn");
    const cancelBtn = document.getElementById("cancelBtn");

    fullName.removeAttribute("readonly");
    phone.removeAttribute("readonly");
    fullName.classList.remove("input-readonly");
    phone.classList.remove("input-readonly");

    cancelBtn.style.display = "inline-block";
    saveBtn.style.display = "inline-block";
    editBtn.style.display = "none";

    cancelBtn.addEventListener("click", function (e) {
        e.preventDefault();
        cancelEditing();
    }, { once: true }); 
}

function cancelEditing() {
    const fullName = document.querySelector('[name="AccountViewModel.FullName"]');
    const phone = document.querySelector('[name="AccountViewModel.PhoneNumber"]');
    const editBtn = document.getElementById("editBtn");
    const saveBtn = document.getElementById("saveBtn");
    const cancelBtn = document.getElementById("cancelBtn");

    fullName.value = fullName.defaultValue;
    phone.value = phone.defaultValue;

    fullName.setAttribute("readonly", true);
    phone.setAttribute("readonly", true);
    fullName.classList.add("input-readonly");
    phone.classList.add("input-readonly");

    editBtn.style.display = "inline-block";
    saveBtn.style.display = "none";
    cancelBtn.style.display = "none";
}

document.addEventListener('DOMContentLoaded', function () {
    const menuItems = document.querySelectorAll('.menu-item[data-section]');
    const sections = document.querySelectorAll('.account-content');

    menuItems.forEach(item => {
        item.addEventListener('click', function (e) {
            e.preventDefault();

            menuItems.forEach(i => i.classList.remove('active'));
            sections.forEach(sec => sec.classList.remove('active'));

            this.classList.add('active');
            const target = this.getAttribute('data-section');
            document.getElementById(target)?.classList.add('active');
        });
    });

    // Notification Tabs
    document.querySelectorAll('.tab-btn').forEach(btn => {
        btn.addEventListener('click', function () {
            document.querySelectorAll('.tab-btn').forEach(b => b.classList.remove('active'));
            this.classList.add('active');

            const type = this.getAttribute('data-tab');
            document.querySelectorAll('.notif-item').forEach(item => {
                if (type === 'all' || item.getAttribute('data-type') === type) {
                    item.style.display = 'flex';
                } else {
                    item.style.display = 'none';
                }
            });
        });
    });
});

// ============================
// OPEN MODAL
// ============================
function openAddressModal(id = null) {

    const modal = $("#addressModal");
    const form = $("#addressForm");

    form.trigger("reset");
    $("#addressId").val(id ?? "");

    $("#modalTitle").text(id ? "Edit Address" : "Add New Address");

    if (id) {
        $.ajax({
            url: "/Address/GetAddress",
            type: "GET",
            data: { id: id },
            success: function (addr) {
                $("#addressTitle").val(addr.title);
                $("#addressCity").val(addr.city);
                $("#addressDetailed").val(addr.detailedAddress);
                $("#addressDefault").prop("checked", addr.isDefault);
                $("#phoneNumber").val(addr.phoneNumber);
            }
        });
    }

    modal.addClass("active");
}

// ============================
// CLOSE MODAL
// ============================
function closeAddressModal() {
    $("#addressModal").removeClass("active");
}

// ============================
// SUBMIT (ADD + EDIT)
// ============================
$("#addressForm").on("submit", function (e) {
    e.preventDefault();

    const submitBtn = $("#addressForm button[type='submit']");

    submitBtn.prop("disabled", true).text("Saving...");

    const id = $("#addressId").val();

    const data = {
        Title: $("#addressTitle").val(),
        City: $("#addressCity").val(),
        DetailedAddress: $("#addressDetailed").val(),
        IsDefault: $("#addressDefault").is(":checked"),
        PhoneNumber: $("#phoneNumber").val()
    };

    const url = id
        ? `/Address/EditAddress?id=${id}`
        : `/Address/AddAddress`;

    $.ajax({
        url: url,
        method: "POST",
        contentType: "application/json",
        data: JSON.stringify(data),

        success: function (resp) {

            // ✔ Re-enable button
            submitBtn.prop("disabled", false).text("Save Address");

            if (!resp.success) {
                alert(resp.message);
                return;
            }

            closeAddressModal();
            refreshAddresses();
            alert(resp.message);
        },

        error: function () {
            submitBtn.prop("disabled", false).text("Save Address");
            alert("Something went wrong.");
        }
    });
});

// ============================
// DELETE ADDRESS
// ============================
function deleteAddress(id) {

    if (!confirm("Are you sure you want to delete this address?")) return;

    $.ajax({
        url: "/Address/DeleteAddress",
        type: "POST",
        data: { id: id },

        success: function (resp) {
            refreshAddresses();
            alert(resp.message);
        }
    });
}

// ============================
// REFRESH LIST
// ============================
function refreshAddresses() {
    $.ajax({
        url: "/Address/GetUserAddresses",
        type: "GET",
        success: function (html) {
            $("#addressesGrid").html(html);
        }
    });
}

// ============================
// CLOSE WHEN BACKGROUND CLICK
// ============================
$("#addressModal").on("click", function (e) {
    if (e.target === this)
        closeAddressModal();
});
