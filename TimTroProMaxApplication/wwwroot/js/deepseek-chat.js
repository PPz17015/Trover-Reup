(function () {
    const css = `
#gc-toggle{position:fixed;right:20px;bottom:20px;z-index:9999;background:#2563eb;color:#fff;border:none;width:52px;height:52px;border-radius:50%;box-shadow:0 6px 22px -8px rgba(0,0,0,.3);cursor:pointer}
#gc-window{position:fixed;right:20px;bottom:84px;width:320px;max-height:65vh;display:none;flex-direction:column;background:#fff;border:1px solid #e5e7eb;border-radius:12px;box-shadow:0 10px 30px rgba(0,0,0,.15);z-index:9999;overflow:hidden}
#gc-header{padding:10px 12px;font-weight:700;background:#f8fafc;border-bottom:1px solid #eef2f7}
#gc-body{padding:10px;overflow:auto;display:flex;flex-direction:column;gap:8px}
.gc-msg{border-radius:10px;padding:8px 10px;max-width:85%}
.gc-user{align-self:flex-end;background:#2563eb;color:#fff}
.gc-bot{align-self:flex-start;background:#f3f4f6;color:#111}
#gc-input{display:flex;gap:6px;border-top:1px solid #eef2f7;padding:8px}
#gc-input input{flex:1 1 auto;height:36px;border:1px solid #e5e7eb;border-radius:8px;padding:0 10px}
#gc-input button{height:36px;padding:0 12px;background:#2563eb;border:none;color:#fff;border-radius:8px;font-weight:700;cursor:pointer}
.gc-hint{font-size:11px;color:#6b7280;margin:4px 8px 8px}
`;
    const style = document.createElement('style'); style.innerHTML = css; document.head.appendChild(style);

    const btn = document.createElement('button');
    btn.id = 'gc-toggle';
    btn.title = 'Chat';
    btn.innerHTML = '<i class="fas fa-comment-dots"></i>';
    document.body.appendChild(btn);

    const win = document.createElement('div');
    win.id = 'gc-window';
    win.innerHTML = `
        <div id="gc-header">Trợ lý ảo</div>
        <div id="gc-body"></div>
        <div class="gc-hint">Tin nhắn của bạn sẽ được gửi tới máy chủ và xử lý bởi Deepseek.</div>
        <div id="gc-input">
            <input type="text" placeholder="Nhập câu hỏi..." />
            <button type="button">Gửi</button>
        </div>`;
    document.body.appendChild(win);

    const body = win.querySelector('#gc-body');
    const input = win.querySelector('#gc-input input');
    const sendBtn = win.querySelector('#gc-input button');
    const history = [];

    function addMsg(text, cls) {
        const div = document.createElement('div');
        div.className = 'gc-msg ' + cls;
        div.textContent = text;
        body.appendChild(div);
        body.scrollTop = body.scrollHeight;
    }

    async function send() {
        const text = input.value.trim();
        if (!text) return;
        input.value = '';
        history.push({ role: 'user', content: text });
        addMsg(text, 'gc-user');
        addMsg('Đang soạn trả lời...', 'gc-bot');
        try {
            const res = await fetch('/Chatbot/DeepseekChat', {
                method: 'POST',
                headers: { 'Content-Type': 'application/json' },
                body: JSON.stringify({ messages: history })
            });

            if (res.redirected && res.url && res.url.includes('/Auth/Login')) {
                body.lastChild.textContent = 'Vui lòng đăng nhập để dùng chatbot.';
                return;
            }

            const textBody = await res.text();
            if (!res.ok) {
                try {
                    const j = JSON.parse(textBody);
                    body.lastChild.textContent = j.message || 'Không thể gửi yêu cầu. Vui lòng thử lại.';
                } catch {
                    body.lastChild.textContent = 'Không thể gửi yêu cầu. Vui lòng thử lại.';
                }
                return;
            }

            const data = JSON.parse(textBody);
            const botText = (data && data.success && data.reply) ? data.reply
                : (data && data.message) ? data.message
                    : 'Xin lỗi, có lỗi xảy ra.';
            body.lastChild.textContent = botText;
            history.push({ role: 'assistant', content: botText });
        } catch (e) {
            body.lastChild.textContent = 'Không thể gửi yêu cầu. Vui lòng thử lại.';
            console.error('Deepseek chat error:', e);
        }
    }

    btn.addEventListener('click', () => {
        win.style.display = (win.style.display === 'none' || !win.style.display) ? 'flex' : 'none';
    });
    sendBtn.addEventListener('click', send);
    input.addEventListener('keydown', e => { if (e.key === 'Enter') send(); });
})();