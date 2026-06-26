document.addEventListener('DOMContentLoaded', () => {
  // Tabs
  const links = document.querySelectorAll('.tab-link');
  const tabs = document.querySelectorAll('.tab-content');
  links.forEach(l => l.addEventListener('click', e => {
    e.preventDefault();
    const id = l.dataset.tab;
    links.forEach(a => a.classList.remove('active'));
    l.classList.add('active');
    tabs.forEach(t => t.classList.toggle('active', t.id === `tab-${id}`));
  }));

  // Demo data for posted/saved
  const demo = [
    { id:1, title:'Phòng trọ đẹp, gần trung tâm Q1', price:'2.5 triệu/tháng', location:'Quận 1, TP.HCM', area:'25m²', rooms:'1PN', image:'https://images.unsplash.com/photo-1560448204-e02f11c3d0e2?w=400&h=300&fit=crop' },
    { id:2, title:'Căn hộ 2PN, view sông', price:'8.5 triệu/tháng', location:'Quận 7, TP.HCM', area:'65m²', rooms:'2PN', image:'https://images.unsplash.com/photo-1522708323590-d24dbb6b0267?w=400&h=300&fit=crop' }
  ];

  const postedGrid = document.getElementById('postedGrid');
  const savedGrid = document.getElementById('savedGrid');
  if (postedGrid) postedGrid.innerHTML = cards(demo);
  if (savedGrid) savedGrid.innerHTML = cards(demo.slice().reverse());

  // History
  const historyList = document.getElementById('historyList');
  if (historyList) historyList.innerHTML = `
    <div class="list-item"><div class="list-item-icon"><i class="fas fa-receipt"></i></div><div class="list-item-content"><div class="list-item-title">Thanh toán gói VIP 7 ngày</div><div class="list-item-subtitle">Mã đơn #INV-2025-0001 • 120.000đ • 02/09/2025</div></div></div>
    <div class="list-item"><div class="list-item-icon"><i class="fas fa-rotate"></i></div><div class="list-item-content"><div class="list-item-title">Gia hạn tin đăng #12345</div><div class="list-item-subtitle">30.000đ • 28/08/2025</div></div></div>
  `;
});

function cards(items){
  return items.map(p => `
    <a class="property-card" href="../Hero/search/property-detail.html?id=${p.id}">
      <div class="property-image"><img src="${p.image}" alt="${p.title}"></div>
      <div class="property-content">
        <div class="property-price">${p.price}</div>
        <h3 class="property-title">${p.title}</h3>
        <div class="property-location"><i class="fas fa-map-marker-alt"></i>${p.location}</div>
        <div class="property-features">
          <span class="feature-item"><i class="fas fa-bed"></i>${p.rooms}</span>
          <span class="feature-item"><i class="fas fa-ruler-combined"></i>${p.area}</span>
        </div>
      </div>
    </a>
  `).join('');
}

