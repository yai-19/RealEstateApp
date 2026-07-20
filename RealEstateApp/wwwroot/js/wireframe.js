const body = document.body;
const btnLight = document.getElementById('btn-light');
const btnDark = document.getElementById('btn-dark');

function setTheme(t) {
  body.setAttribute('data-theme', t);
  if (btnLight) btnLight.classList.toggle('on', t === 'light');
  if (btnDark) btnDark.classList.toggle('on', t === 'dark');
  localStorage.setItem('theme', t);
}

if (btnLight) btnLight.onclick = () => setTheme('light');
if (btnDark) btnDark.onclick = () => setTheme('dark');

// Load saved theme
const savedTheme = localStorage.getItem('theme') || 'light';
setTheme(savedTheme);
