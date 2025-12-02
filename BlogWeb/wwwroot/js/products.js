document.addEventListener("DOMContentLoaded", loadProducts);

function loadProducts() {
    fetch("/Products/GetAll")
        .then(r => r.json())
        .then(x => {
            let html = '';
            if (x.success && x.data.length > 0) {
                for (let p of x.data) {
                    html += `<tr>
                        <td>${p.productId}</td>
                        <td>${p.productName}</td>
                        <td>${p.productWeight}</td>
                        <td>${p.productLength}</td>
                        <td>${p.productWidth}</td>
                        <td>
                          <a href="/Products/Edit?id=${p.productId}" 
                                class="btn btn-success btn-sm">Edit</a>
                          <button onclick="deleteProduct(${p.productId})"
                                class="btn btn-danger btn-sm">Delete</button>
                        </td>
                    </tr>`;
                }
            } 
            document.getElementById("list-products").innerHTML = html;
        })
}


function deleteProduct(id) {
    if (!confirm('Are you sure to delete?')) return;
    fetch(`/Products/Delete/${id}`, {
        method: 'POST',
    })
        .then(r => r.json())
        .then(result => {
            if (result.success) {
                loadProducts();
            }
        });
}

