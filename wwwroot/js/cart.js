// cart.js
(function () {
    // Initialize state from server side (if page provided CART_INITIAL)
    var model = window.CART_INITIAL || { CartItems: [], SubTotal: 0 };

    function formatMoney(v) {
        return v.toFixed(2);
    }

    function updateSummaryUI(subtotal) {
        var shipping = subtotal >= 100 || subtotal === 0 ? 0 : 9.99;
        var total = subtotal + shipping;
        $('#subtotal').text('$' + formatMoney(subtotal));
        $('#shipping').text(shipping === 0 ? 'Free' : '$' + formatMoney(shipping));
        $('#total').text('$' + formatMoney(total));
    }

    function updateNavCartCount(count) {
        var el = document.getElementById('cartCount');
        if (el) el.innerText = count;
    }

    // read antiforgery token from page (ensure _Layout has @Html.AntiForgeryToken() somewhere or add manually)
    function getAntiForgeryToken() {
        var token = $('input[name="__RequestVerificationToken"]').val();
        return token || '';
    }

    // Add to cart - this function can be used from product details page
    window.addToCart = function (productId, btn) {
        $.ajax({
            url: '/Cart/AddToCart',
            method: 'POST',
            data: {
                productId: productId,
                __RequestVerificationToken: getAntiForgeryToken()
            },
            success: function (res) {
                if (res.success) {
                    // update nav count
                    updateNavCartCount(res.cartCount);
                    // optional visual feedback
                    if (btn) showAddedEffect(btn);
                } else {
                    alert(res.message || "Failed to add");
                }
            },
            error: function () {
                alert('Server error adding item');
            }
        });
    };

    window.showAddedEffect = function (btn) {
        var $btn = $(btn);
        var original = $btn.html();
        $btn.html('<i class="fas fa-check"></i> Added');
        $btn.css('background', 'linear-gradient(135deg, #10b981 0%, #059669 100%)');
        setTimeout(function () {
            $btn.html(original);
            $btn.css('background', '');
        }, 1500);
    };

    // update quantity
    window.updateQuantity = function (productId, change, btn) {
        var $qtyInput = $('#qty-' + productId);
        var newQty = parseInt($qtyInput.val() || 0) + change;
        if (newQty < 1) newQty = 1;

        $.ajax({
            url: '/Cart/UpdateQuantity',
            method: 'POST',
            data: {
                productId: productId,
                quantity: newQty,
                __RequestVerificationToken: getAntiForgeryToken()
            },
            success: function (res) {
                if (res.success) {
                    $('#qty-' + productId).val(res.newQuantity);
                    $('#total-' + productId).text(res.itemTotal.toFixed(2));
                    updateSummaryUI(res.cartSubtotal);
                    updateNavCartCount(calculateNavCountFromDom());
                } else {
                    alert(res.message || 'Cannot update quantity');
                }
            },
            error: function () {
                alert('Server error updating quantity');
            }
        });
    };

    // remove item
    window.removeFromCart = function (productId, btn) {
        if (!confirm('Remove this item from cart?')) return;

        $.ajax({
            url: '/Cart/RemoveFromCart',
            method: 'POST',
            data: {
                productId: productId,
                __RequestVerificationToken: getAntiForgeryToken()
            },
            success: function (res) {
                if (res.success) {
                    // remove DOM element
                    $(btn).closest('.cart-item').remove();
                    updateSummaryUI(res.cartSubtotal);
                    updateNavCartCount(calculateNavCountFromDom());
                    // if no items left show empty message
                    if ($('.cart-item').length === 0) {
                        $('#cartItems').html('<div class="empty-cart"><i class="fas fa-shopping-cart"></i><h3>Your cart is empty</h3><p>Add some items to get started!</p><a href="' + window.location.origin + '" class="checkout-btn" style="max-width:200px;margin:0 auto;">Start Shopping</a></div>');
                    }
                } else {
                    alert(res.message || 'Cannot remove item');
                }
            },
            error: function () {
                alert('Server error removing item');
            }
        });
    };

    function calculateNavCountFromDom() {
        var sum = 0;
        $('.quantity-input').each(function () {
            var v = parseInt($(this).val() || 0);
            if (!isNaN(v)) sum += v;
        });
        return sum;
    }

    // initialize UI values
    $(document).ready(function () {
        // if server passed initial model
        if (model && model.CartItems) {
            // already rendered by Razor partials; set summary from server
            updateSummaryUI(model.SubTotal);
            updateNavCartCount(model.CartItems.reduce(function (s, it) { return s + it.Quantity; }, 0));
        } else {
            // fallback: compute from DOM
            updateSummaryUI(calculateSubtotalFromDom());
            updateNavCartCount(calculateNavCountFromDom());
        }
    });

    function calculateSubtotalFromDom() {
        var subtotal = 0;
        $('.cart-item').each(function () {
            var productId = $(this).data('id');
            var qty = parseInt($('#qty-' + productId).val() || 0);
            var priceText = $(this).find('.cart-item-price').text().replace(/[^0-9\.\,]/g, '');
            var price = parseFloat(priceText) || 0;
            subtotal += price * qty;
        });
        return subtotal;
    }

})();
