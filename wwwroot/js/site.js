// 通用 Ajax 辅助函数
async function postJson(url, data) {
    const res = await fetch(url, {
        method: 'POST',
        headers: {
            'Content-Type': 'application/json',
            'RequestVerificationToken': getAntiForgeryToken()
        },
        body: JSON.stringify(data || {})
    });
    if (res.status === 401) {
        window.location.href = '/Account/Login';
        throw new Error('未登录');
    }
    const ct = res.headers.get('content-type') || '';
    if (ct.indexOf('application/json') >= 0) {
        return res.json();
    }
    return res.text();
}

function getAntiForgeryToken() {
    const el = document.querySelector('input[name="__RequestVerificationToken"]');
    return el ? el.value : '';
}

// 收藏切换（Ajax）
async function toggleFavorite(goodsId, btn) {
    try {
        const data = await postJson('/Favorite/Toggle', { goodsId: goodsId });
        if (data.success) {
            btn.classList.toggle('faved', data.isFavorited);
            btn.textContent = data.isFavorited ? '已收藏' : '收藏';
        } else {
            alert(data.message || '操作失败');
        }
    } catch (e) {
        console.error(e);
    }
}

// 提交评论（Ajax）
async function submitComment(goodsId) {
    const input = document.getElementById('commentContent');
    const rating = document.getElementById('commentRating');
    if (!input || !input.value.trim()) { alert('请输入评论内容'); return; }
    try {
        const data = await postJson('/Comment/Create', {
            goodsId: goodsId,
            content: input.value.trim(),
            rating: rating ? parseInt(rating.value) : 5
        });
        if (data.success) {
            location.reload();
        } else {
            alert(data.message || '评论失败');
        }
    } catch (e) {
        console.error(e);
    }
}

// 搜索自动补全（Ajax）
async function setupSearchSuggest(inputId, listId) {
    const input = document.getElementById(inputId);
    const list = document.getElementById(listId);
    if (!input || !list) return;
    let timer = null;
    input.addEventListener('input', () => {
        clearTimeout(timer);
        timer = setTimeout(async () => {
            const kw = input.value.trim();
            if (!kw) { list.innerHTML = ''; list.style.display = 'none'; return; }
            try {
                const res = await fetch('/Search/Suggest?keyword=' + encodeURIComponent(kw));
                const items = await res.json();
                list.innerHTML = '';
                items.forEach(it => {
                    const a = document.createElement('a');
                    a.href = '/Goods/Details/' + it.id;
                    a.textContent = it.title;
                    list.appendChild(a);
                });
                list.style.display = items.length ? 'block' : 'none';
            } catch (e) { console.error(e); }
        }, 250);
    });
    document.addEventListener('click', (e) => {
        if (!list.contains(e.target) && e.target !== input) list.style.display = 'none';
    });
}
