
function toggleFavorite(btn, event) {
    event.stopPropagation();
    const productId = btn.getAttribute("data-id");

    // Toggle UI
    const icon = btn.querySelector('i');
    const path = btn.querySelector('svg path');

    if (icon) {
        // <i> icon logic
        if (icon.classList.contains('far')) {
            icon.classList.remove('far');
            icon.classList.add('fas');
            btn.style.borderColor = '#ef4444';
            btn.style.color = '#ef4444';
            btn.classList.add('active');
        } else {
            icon.classList.remove('fas');
            icon.classList.add('far');
            btn.style.borderColor = '';
            btn.style.color = '';
            btn.classList.remove('active');
        }

    }

    else if (path) {
        // <svg path> logic
        if (btn.classList.contains('active')) {
            btn.classList.remove('active');
            path.setAttribute('fill', 'none');
            btn.style.borderColor = '';
            btn.style.color = '';
        } else {
            btn.classList.add('active');
            path.setAttribute('fill', 'red');
            btn.style.borderColor = '#ef4444';
            btn.style.color = '#ef4444';
        }
    }

    // Update DB
    $.ajax({
        url: "/User/AddToFavourite",
        type: "POST",
        data: { id: productId },
        headers: {
            "RequestVerificationToken": $('input[name="__RequestVerificationToken"]').val()
        },
        success: function (data) {
            if (data.isFavorite) {
                btn.classList.add("active");
            } else {
                btn.classList.remove("active");
                // optional: reset icon/svg based on DB
            }
        },
        error: function (xhr, status, error) {
            console.error("Error:", error);
        }
    });
}
