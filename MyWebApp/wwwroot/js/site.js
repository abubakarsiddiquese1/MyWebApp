const el = id => document.getElementById(id);
const token = () =>
    document.querySelector('#productEntryForm input[name="__RequestVerificationToken"]').value;

function openProductForm() {
    el("productEntryForm").reset();
    el("productId").value = "";
    el("formTitle").textContent = "Add New Product";
    el("productForm").style.display = "block";
}

function closeProductForm() {
    el("productForm").style.display = "none";
}

async function saveProduct() {
    if (!el("productEntryForm").reportValidity()) return;

    const product = {
        productId: Number(el("productId").value) || 0,
        productName: el("productName").value.trim(),
        productPrice: Number(el("productPrice").value),
        productVariation: el("productVariation").value.trim()
    };

    const res = await fetch("/Dashboard/SaveProduct", {
        method: "POST",
        headers: { "Content-Type": "application/json", "RequestVerificationToken": token() },
        body: JSON.stringify(product)
    });

    if (res.ok) location.reload();
    else alert("Save nahi hua: " + res.status);
}

async function editProduct(id) {
    const res = await fetch(`/Dashboard/GetProduct/${id}`);
    if (!res.ok) return alert("Product nahi mila");
    const p = await res.json();

    openProductForm();
    el("formTitle").textContent = "Update Product";
    el("productId").value = p.productId;
    el("productName").value = p.productName;
    el("productPrice").value = p.productPrice;
    el("productVariation").value = p.productVariation;
}

async function deleteProduct(id) {
    if (!confirm("Are you sure you want to delete this product?")) return;

    const res = await fetch(`/Dashboard/DeleteProduct/${id}`, {
        method: "POST",
        headers: { "RequestVerificationToken": token() }
    });

    if (res.ok) location.reload();
    else alert("Delete nahi hua: " + res.status);
}