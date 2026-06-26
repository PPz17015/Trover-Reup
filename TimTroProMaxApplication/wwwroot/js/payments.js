document.addEventListener('DOMContentLoaded', () => {
  const form = document.getElementById('paymentForm');
  const cardFields = document.getElementById('cardFields');
  form.addEventListener('change', (e) => {
    if (e.target.name === 'method') {
      const isCard = e.target.value === 'card';
      cardFields.style.display = isCard ? 'block' : 'none';
    }
  });

  document.getElementById('applyCoupon')?.addEventListener('click', () => alert('Áp dụng mã (demo)'));
  form.addEventListener('submit', (e) => { e.preventDefault(); alert('Thanh toán thành công (demo)'); });
});

