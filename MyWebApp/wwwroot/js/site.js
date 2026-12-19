
let products = [];
let productId = 1;

function openProductForm() {
    document.getElementById("productForm").style.display = "block";
    document.getElementById("formTitle").textContent = "Add New Product";
}

function closeProductForm() {
    document.getElementById("productEntryForm").reset();
    document.getElementById("productId").value = "";
    document.getElementById("productForm").style.display = "none";
}

function saveProduct() {
    const form = document.getElementById("productEntryForm");

    if (!form.reportValidity()) {
        return;
    }

    let id = document.getElementById("productId").value;
    let name = document.getElementById("productName").value.trim();
    let price = document.getElementById("productPrice").value;
    let variation = document.getElementById("productVariation").value.trim();

    if (id) {
        let product = products.find(p => p.id == id);

        if (!product) return;

        product.name = name;
        product.price = price;
        product.variation = variation;
    } else {
        products.push({
            id: productId++,
            name: name,
            price: price,
            variation: variation
        });
    }

    displayProducts();
    closeProductForm();
}

function displayProducts() {
    let list = document.getElementById("productList");

    list.innerHTML = "";

    if (products.length === 0) {
        list.innerHTML = `
            <tr>
                <td colspan="4" class="empty-message">
                    No products added yet.
                </td>
            </tr>
        `;
        return;
    }

    products.forEach(product => {
        const row = document.createElement("tr");

        [product.name, "Rs. " + product.price, product.variation]
            .forEach(value => {
                const cell = document.createElement("td");
                cell.textContent = value;
                row.appendChild(cell);
            });

        const actionCell = document.createElement("td");

        actionCell.innerHTML = `
            <button class="btn-update" onclick="editProduct(${product.id})">
                Update
            </button>

            <button class="btn-delete" onclick="deleteProduct(${product.id})">
                Delete
            </button>
        `;

        row.appendChild(actionCell);
        list.appendChild(row);
    });
}

function editProduct(id) {
    let product = products.find(p => p.id == id);

    if (!product) return;

    document.getElementById("productId").value = product.id;
    document.getElementById("productName").value = product.name;
    document.getElementById("productPrice").value = product.price;
    document.getElementById("productVariation").value = product.variation;

    document.getElementById("formTitle").textContent = "Update Product";
    document.getElementById("productForm").style.display = "block";
}

function deleteProduct(id) {
    if (!confirm("Are you sure you want to delete this product?")) {
        return;
    }

    products = products.filter(p => p.id != id);

    displayProducts();
}
