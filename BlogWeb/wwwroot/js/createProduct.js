function saveEdit() {
    const product = {
        ProductId: window.productId,
        ProductName: document.querySelector("[asp-for='ProductName']").value.trim(),
        ProductWeight: document.querySelector("[asp-for='ProductWeight']").value.trim(),
        ProductLength: document.querySelector("[asp-for='ProductLength']").value.trim() || null,
        ProductWidth: document.querySelector("[asp-for='ProductWidth']").value.trim() || null
    };

    fetch("/Products/Update", {
        method: "POST",
        headers: { "Content-Type": "application/json" },
        body: JSON.stringify(product)
    })
        .then(r => r.json())
        .then(res => {
            alert(res.message || "Đã lưu!");
            if (res.success) {
                setTimeout(() => location.href = "/Products", 800);
            }
        });
}