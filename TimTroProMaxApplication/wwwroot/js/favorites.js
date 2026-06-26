document.addEventListener('DOMContentLoaded', () => {
  const grid = document.getElementById('favoritesGrid');
  const items = [
    { id:1, title:'Phòng trọ đẹp, gần trung tâm Q1', price:'2.5 triệu/tháng', location:'Quận 1, TP.HCM', area:'25m²', rooms:'1PN', image:'https://images.unsplash.com/photo-1560448204-e02f11c3d0e2?w=400&h=300&fit=crop' },
    { id:4, title:'Căn hộ mini full nội thất', price:'3.2 triệu/tháng', location:'Bình Thạnh, TP.HCM', area:'30m²', rooms:'Studio', image:'https://images.unsplash.com/photo-1502672260266-1c1ef2d93688?w=400&h=300&fit=crop' }
  ];
  grid.innerHTML = items.map(p => `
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
});

