document.addEventListener('DOMContentLoaded', () => {
  const list = document.getElementById('notificationsList');
  let items = [
    { id:1, text:'Tin #12345 đã được duyệt', time:'10 phút trước', read:false },
    { id:2, text:'Thanh toán gói VIP thành công', time:'Hôm qua', read:true },
    { id:3, text:'Tin #12346 sắp hết hạn', time:'2 ngày trước', read:false }
  ];

  function render(){
    list.innerHTML = items.map(n => `
      <div class="list-item" data-id="${n.id}" style="background:${n.read ? 'transparent' : 'rgba(255,107,53,0.06)'}">
        <div class="list-item-content">
          <div class="list-item-title">${n.text}</div>
          <div class="list-item-subtitle">${n.time}</div>
        </div>
        <div class="btn-group">
          ${n.read ? '' : '<button class="btn btn-outline btn-sm" data-action="read">Đã đọc</button>'}
          <button class="btn btn-outline btn-sm" data-action="delete">Xóa</button>
        </div>
      </div>
    `).join('');
  }

  render();

  list.addEventListener('click', (e)=>{
    const btn = e.target.closest('button');
    if (!btn) return;
    const row = e.target.closest('.list-item');
    const id = parseInt(row.dataset.id, 10);
    const action = btn.dataset.action;
    if (action === 'read') items = items.map(n => n.id===id ? ({...n, read:true}) : n);
    if (action === 'delete') items = items.filter(n => n.id!==id);
    render();
  });

  document.getElementById('markAllRead').addEventListener('click', ()=>{ items = items.map(n => ({...n, read:true})); render(); });
  document.getElementById('clearAll').addEventListener('click', ()=>{ items = []; render(); });
});

