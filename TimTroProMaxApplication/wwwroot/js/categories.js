// Simple categories page loader (demo data). In real app, fetch from API or timtro mirror
(function(){
  function getMockData(category){
    const base = [
      { id:1, title:'Phòng trọ đẹp, gần trung tâm Q1', price:'2.5 triệu/tháng', location:'Quận 1, TP.HCM', area:'25m²', rooms:'1 phòng ngủ', image:'https://images.unsplash.com/photo-1560448204-e02f11c3d0e2?w=400&h=300&fit=crop', owner:'Anh Minh', ownerAvatar:'https://images.unsplash.com/photo-1472099645785-5658abf4ff4e?w=40&h=40&fit=crop&crop=face', time:'2 giờ trước'},
      { id:2, title:'Căn hộ 2PN, view sông', price:'8.5 triệu/tháng', location:'Quận 7, TP.HCM', area:'65m²', rooms:'2 phòng ngủ', image:'https://images.unsplash.com/photo-1522708323590-d24dbb6b0267?w=400&h=300&fit=crop', owner:'Chị Lan', ownerAvatar:'https://images.unsplash.com/photo-1494790108755-2616b612b786?w=40&h=40&fit=crop&crop=face', time:'5 giờ trước'},
      { id:3, title:'Nhà 3 tầng, sân vườn', price:'15 triệu/tháng', location:'Quận 2, TP.HCM', area:'120m²', rooms:'4 phòng ngủ', image:'https://images.unsplash.com/photo-1564013799919-ab600027ffc6?w=400&h=300&fit=crop', owner:'Anh Tuấn', ownerAvatar:'https://images.unsplash.com/photo-1507003211169-0a1dd7228f2d?w=40&h=40&fit=crop&crop=face', time:'1 ngày trước'},
      { id:4, title:'Căn hộ mini full nội thất', price:'3.2 triệu/tháng', location:'Bình Thạnh, TP.HCM', area:'30m²', rooms:'Studio', image:'https://images.unsplash.com/photo-1502672260266-1c1ef2d93688?w=400&h=300&fit=crop', owner:'Chị Hương', ownerAvatar:'https://images.unsplash.com/photo-1438761681033-6461ffad8d80?w=40&h=40&fit=crop&crop=face', time:'3 giờ trước'}
    ];
    switch(category){
      case 'room': return base.filter((_,i)=>[0,3].includes(i));
      case 'apartment': return base.filter((_,i)=>[1,3].includes(i));
      case 'house': return base.filter((_,i)=>[2].includes(i));
      case 'mini': return base.filter((_,i)=>[3].includes(i));
      default: return base;
    }
  }

  function render(items){
    const grid = document.getElementById('categoryGrid');
    if(!grid) return;
    grid.innerHTML = items.map(p=>`
      <a class="property-card" href="../Hero/search/property-detail.html?id=${p.id}">
        <div class="property-image">
          <img src="${p.image}" alt="${p.title}">
        </div>
        <div class="property-content">
          <div class="property-price">${p.price}</div>
          <h3 class="property-title">${p.title}</h3>
          <div class="property-location"><i class="fas fa-map-marker-alt"></i>${p.location}</div>
          <div class="property-features">
            <span class="feature-item"><i class="fas fa-bed"></i>${p.rooms}</span>
            <span class="feature-item"><i class="fas fa-ruler-combined"></i>${p.area}</span>
          </div>
          <div class="property-footer">
            <div class="property-owner">
              <img class="owner-avatar" src="${p.ownerAvatar}" alt="${p.owner}">
              <span class="owner-name">${p.owner}</span>
            </div>
            <div class="property-time">${p.time}</div>
          </div>
        </div>
      </a>
    `).join('');
  }

  function init(){
    const category = window.__CATEGORY__ || 'room';
    const data = getMockData(category);
    render(data);
  }

  window.initCategoriesPage = init;
  document.addEventListener('DOMContentLoaded', init);
})();

