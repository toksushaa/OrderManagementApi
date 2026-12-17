// ===== Работа с токеном =====
function getToken() { return localStorage.getItem("token"); }
function getRole() { return localStorage.getItem("role"); }
function getUsername() { return localStorage.getItem("username"); }

function setAuth(token, role, username) {
    localStorage.setItem("token", token);
    localStorage.setItem("role", role);
    localStorage.setItem("username", username);
}

function logout() {
    localStorage.clear();
    location.href = "index.html";
}

// ===== Заголовки для API =====
function authHeaders() {
    return getToken() ? { "Authorization": "Bearer " + getToken() } : {};
}

// ===== Работа с корзиной =====
function addToCart(product) {
    let cart = JSON.parse(localStorage.getItem("cart")) || [];

    const existing = cart.find(item => item.id === product.id);

    if (existing) {
        existing.quantity = (existing.quantity || 1) + 1;
    } else {
        cart.push({
            id: product.id,
            name: product.name,
            price: product.price,
            imageUrl: product.imageUrl,
            quantity: 1 // Всегда добавляем с количеством 1
        });
    }

    localStorage.setItem("cart", JSON.stringify(cart));
    updateNav();
    alert("Ура! Товар добавлен в корзину 😻");
}

// ===== Навигация (шапка) =====
function updateNav() {
    const nav = document.getElementById("nav-auth");
    if (!nav) return;

    const cart = JSON.parse(localStorage.getItem("cart")) || [];
    // Считаем общее количество штук, а не просто уникальных товаров
    const cartCount = cart.reduce((sum, item) => sum + (item.quantity || 1), 0);

    if (getToken()) {
        nav.innerHTML = `
            <a href="cart.html" class="btn btn-outline-light btn-sm me-3">🛒 Корзина (${cartCount})</a>
            <span class="text-light me-3">
                Привет, <b>${getUsername()}</b> (${getRole()})
            </span>
            ${getRole() === "Seller"
                ? '<a href="seller.html" class="btn btn-warning btn-sm me-2">Кабинет</a>'
                : ''}
            <button onclick="logout()" class="btn btn-outline-light btn-sm">Выйти</button>`;
    } else {
        nav.innerHTML = `
            <a href="cart.html" class="btn btn-outline-light btn-sm me-3">🛒 Корзина (${cartCount})</a>
            <a href="login.html" class="btn btn-outline-light btn-sm me-2">Вход</a>
            <a href="register.html" class="btn btn-warning btn-sm">Регистрация</a>`;
    }
}