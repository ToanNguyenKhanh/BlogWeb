function deleteData(productId) {
    if (!confirm("Are you sure you want delete this item")) return;

    fetch(`/Products/Delete/${productId}`, {
        method: 'POST',
        headers: {
            'Content-Type': 'application/json',
            'RequestVerificationToken': document.querySelector('input[name="__RequestVerificationToken"]').value
        },
        body: JSON.stringify({ id: productId })  

    })
        .then(response => response.json())
        .then(data => {
            if (data.success) {
                //alert("Deleted successfully!");
                const row = document.getElementById(`row-${productId}`);
                if (row) row.remove();
            } else {
                alert("Delete failed.");
            }
        })
        .catch(error => console.error('Error:', error));
}

function loadProductDetail(id) {
    fetch(`/Product/Details/${id}`)
        .then(res => res.text())
        .then(html => {
            document.getElementById("output").innerHTML = html;
        })
        .catch(err => console.error(err));
}

function editProduct(ProductId) {
    fetch(`/Product/Edit/${id}`)
        .then(res => res.text())
        .then(html => {
            if (data.sucess) {
                document.getElementById("ouput").innterHTML = html;

            }
        })
        .catch(err => console.error(err))
} 
