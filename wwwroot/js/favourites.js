// Remove one item
function removeFromFavorite(productId, btn) {
    $.ajax({
        url: "/User/RemoveFromFavourite", // رابط الأكشن في الـ Controller
        type: 'POST',              // ممكن يكون DELETE حسب تصميمك
        data: { id: productId },   // البيانات اللي هتبعتها للـ server
        headers: {
            "RequestVerificationToken": $('input[name="__RequestVerificationToken"]').val()
        },
        success: function (data) {
            // إزالة العنصر من الـ DOM
            const card = $(btn).closest('.product-card');
            if (card.length) card.remove();

            // تحديث عدد العناصر المفضلة أو أي UI آخر
            updateFavoritesCount();
            toggleEmptyState();

            console.log('Removed from favorites successfully');
        },
        error: function (xhr, status, error) {
            console.error('Error removing favorite:', error);
        }
    });
}


// Clear all
function clearAll() {
    if (!confirm("Are you sure you want to remove all favorites?")) return;

    const btn = document.getElementById("clearFavoritesBtn"); // لو فيه زر
    btn.disabled = true; // تمنع الضغط المتكرر

    $.ajax({
        url: "/User/ClearAllFavourites",
        type: "POST",
        headers: {
            "RequestVerificationToken": $('input[name="__RequestVerificationToken"]').val()
        },
        success: function () {
            document.getElementById("productsGrid").innerHTML = "";
            updateFavoritesCount();
            toggleEmptyState();
            console.log("All favorites cleared.");
        },
        error: function (xhr, status, error) {
            console.error('Error removing favorites:', error);
        },
        complete: function () {
            btn.disabled = false; // إعادة تمكين الزر
        }
    });
}


// Update count
function updateFavoritesCount() {
    const count = document.querySelectorAll(".product-card").length;
    document.getElementById("favoritesCountText").textContent = count;

    const badge = document.querySelector(".favorite-count");
    if (badge) badge.textContent = count;
}

// Toggle empty state UI
function toggleEmptyState() {
    const count = document.querySelectorAll(".product-card").length;

    document.getElementById("emptyState").style.display = count === 0 ? "block" : "none";
    document.querySelector(".section-header").style.display = count === 0 ? "none" : "flex";
}


//function removeFromFavorite(productId, btn) {

//    $.ajax({
//        url: "/User/RemoveFromFavourite",
//        type: "POST",
//        data: { id: productId },
//        headers: {
//            "RequestVerificationToken": $('input[name="__RequestVerificationToken"]').val()
//        },
//        success: function (data) {

//            if (data.removed) {

//                // 1) Remove product card visually
//                const card = btn.closest(".product-card");
//                if (card) {
//                    card.remove();
//                }

//                // 2) If page became empty, show empty state
//                const remaining = document.querySelectorAll(".product-card").length;

//                if (remaining === 0) {
//                    document.querySelector("#productsGrid").innerHTML = `
//                        <div class="empty-state">
//                            <div class="empty-icon">
//                                <i class="fas fa-heart-broken"></i>
//                            </div>
//                            <h2>No Favorites Yet</h2>
//                            <p>Start exploring our products and add your favorites here!</p>
//                            <a href="/Product/All" class="shop-btn">
//                                <i class="fas fa-shopping-bag"></i> Start Shopping
//                            </a>
//                        </div>
//                    `;
//                }
//            }

//        },
//        error: function (xhr, status, error) {
//            console.error("Error:", error);
//        }
//    });
//}

