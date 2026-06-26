document.addEventListener('DOMContentLoaded', () => {
  const list = document.getElementById('manageList');
  const posts = [
    { id: 12345, title: 'Phòng trọ đẹp, gần trung tâm Q1', status: 'Đang hiển thị', date: '02/09/2025' },
    { id: 12346, title: 'Căn hộ 2PN, view sông', status: 'Đã ẩn', date: '28/08/2025' }
  ];
  list.innerHTML = posts.map(p => `
    <div class="list-item">
      <div class="list-item-content">
        <div class="list-item-title">${p.title}</div>
        <div class="list-item-subtitle">Mã tin #${p.id} • ${p.status} • ${p.date}</div>
      </div>
      <div class="btn-group">
        <a class="btn btn-outline btn-sm" href="../post/create.html?edit=${p.id}"><i class="fas fa-pen"></i> Sửa</a>
        <button class="btn btn-outline btn-sm" data-action="promote" data-id="${p.id}"><i class="fas fa-bolt"></i> Nâng cấp</button>
        <button class="btn btn-outline btn-sm" data-action="toggle" data-id="${p.id}"><i class="fas fa-eye-slash"></i> Ẩn/Hiện</button>
        <button class="btn btn-outline btn-sm" data-action="delete" data-id="${p.id}"><i class="fas fa-trash"></i> Xóa</button>
      </div>
    </div>
  `).join('');

  list.addEventListener('click', (e) => {
    const btn = e.target.closest('button');
    if (!btn) return;
    const action = btn.dataset.action;
    const id = btn.dataset.id;
    switch(action){
      case 'promote':
        alert(`Đi đến trang thanh toán để nâng cấp tin #${id} (demo)`);
        break;
      case 'toggle':
        alert(`Đã đổi trạng thái hiển thị của tin #${id} (demo)`);
        break;
      case 'delete':
        if (confirm('Bạn có chắc muốn xóa tin này? (demo)')) btn.closest('.list-item').remove();
        break;
    }
  });
});

