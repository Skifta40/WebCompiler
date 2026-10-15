(function () {
    const starters = {
        python: 'print("Hello, World!")\n',
        csharp: 'using System;\n\nclass Program\n{\n    static void Main()\n    {\n        Console.WriteLine("Hello, World!");\n    }\n}\n'
    };

    window.setupRunner = function (ids) {
        const code = document.getElementById(ids.code);
        const lang = document.getElementById(ids.lang);
        const out = document.getElementById(ids.output);
        const runBtn = document.getElementById(ids.run);
        if (!code || !lang || !out || !runBtn) return;

        // starter code only when the box is empty
        let previous = lang.value;
        if (!code.value.trim()) code.value = starters[lang.value] || '';

        // switching language replaces the code only if it's empty or still an untouched starter
        lang.addEventListener('change', () => {
            const current = code.value.trim();
            if (!current || current === (starters[previous] || '').trim()) {
                code.value = starters[lang.value] || '';
            }
            previous = lang.value;
        });

        runBtn.addEventListener('click', async () => {
            const token = document.querySelector('input[name="__RequestVerificationToken"]')?.value ?? '';
            out.innerText = 'Compiling and running in Docker...';
            runBtn.disabled = true;

            try {
                const response = await fetch('/Home/RunCode', {
                    method: 'POST',
                    headers: {
                        'Content-Type': 'application/x-www-form-urlencoded',
                        'RequestVerificationToken': token
                    },
                    body: new URLSearchParams({ code: code.value, language: lang.value })
                });

                if (response.status === 401) {
                    out.innerText = 'Your session has expired. Please log in again.';
                    return;
                }
                if (!response.ok) {
                    out.innerText = 'The request was rejected. Reload the page and try again.';
                    return;
                }

                const data = await response.json();
                out.innerText = data.output;
            } catch {
                out.innerText = 'Failed to reach server.';
            } finally {
                runBtn.disabled = false;
            }
        });
    };
})();