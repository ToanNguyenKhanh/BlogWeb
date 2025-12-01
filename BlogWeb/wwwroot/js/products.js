//// wwwroot/js/products.js  ← Copy-paste this exact code
//document.addEventListener('click', e => {
//    const btn = e.target.closest('.delete-btn');
//    if (!btn) return;
//    if (!confirm('Delete this product?')) return;

//    const form = new FormData();
//    form.append('id', btn.dataset.id);

//    fetch('/Products/Delete', {
//        method: 'POST',
//        body: form,
//        headers: {
//            'RequestVerificationToken': document.querySelector('input[name="__RequestVerificationToken"]').value
//        }
//    })
//        .then(r => r.json())
//        .then(res => {
//            if (res.success) {
//                btn.closest('tr').remove();
//            } else {
//                alert('Failed');
//            }
//        });
//});