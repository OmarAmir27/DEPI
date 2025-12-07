
function changeImage(index) {
    document.getElementById('mainImage').src = images[index];
    document.querySelectorAll('.thumbnail').forEach((thumb, i) => {
        thumb.classList.toggle('active', i === index);
    });
}

function changeQuantity(delta) {
    const input = document.getElementById('quantityInput');
    let value = parseInt(input.value) + delta;
    if (value < 1) value = 1;
    input.value = value;
}
function addToCart(productId, btn) {
    $.ajax({
        url: '/Cart/AddToCart',
        type: 'POST',
        data: {
            productId: productId,
            quantity: 1
        },
        success: function (res) {
            if (res.success)
            {
                showAddedEffect(btn);
                updateCartCount(response.cartCount);

            }
            else alert(res.message);
        },
        error: function (xhr) {
            alert("Server error: " + xhr.status + " " + xhr.statusText);
        }
    });

}

function updateCartCount(count) {
    $("#cartCount").text(count);
}


function showAddedEffect(btn) {
    const originalText = btn.innerHTML;

    btn.innerHTML = '<i class="fas fa-check"></i> Added!';
    btn.style.background = 'linear-gradient(135deg, #10b981 0%, #059669 100%)';
}

//function showAddedEffect(btn) {
//    const originalText = btn.innerHTML;

//    btn.innerHTML = '<i class="fas fa-check"></i> Added to Cart!';
//    btn.style.background = 'linear-gradient(135deg, #10b981 0%, #059669 100%)';

//    setTimeout(() => {
//        btn.innerHTML = originalText;
//        btn.style.background = '';
//    }, 2000);
//}
