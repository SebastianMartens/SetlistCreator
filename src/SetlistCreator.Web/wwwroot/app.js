window.setlistPrint = function (itemCount) {
    // Temporarily apply the print layout before measuring so the hidden header
    // and the flex list are sized exactly like the final A4 print view.
    const LINE_HEIGHT = 1.1;
    const MAX_FONT    = 100;
    const SAFETY_PX   = 2;

    function fitListToPage(list, initialFontSize) {
        let fontSize = initialFontSize;

        while (fontSize > 10) {
            list.style.fontSize = fontSize + 'px';

            if (list.scrollHeight <= list.clientHeight) {
                return;
            }

            fontSize--;
        }
    }

    function beforePrint() {
        document.body.classList.add('setlist-print-sizing');

        const list = document.querySelector('.setlist-print-content');
        if (!list || itemCount === 0) return;

        list.dataset.prevFontSize = list.style.fontSize;
        const itemH = list.getBoundingClientRect().height / itemCount;
        const fontSize = Math.max(10, Math.min(Math.floor(itemH / LINE_HEIGHT) - SAFETY_PX, MAX_FONT));
        fitListToPage(list, fontSize);
    }

    function afterPrint() {
        document.body.classList.remove('setlist-print-sizing');

        const list = document.querySelector('.setlist-print-content');
        if (!list) return;
        list.style.fontSize = list.dataset.prevFontSize || '';
        delete list.dataset.prevFontSize;
    }

    window.onbeforeprint = beforePrint;
    window.onafterprint = afterPrint;
    window.print();
};

// Setlist Builder: rows are draggable from 768 px (design.md D9). Tells the page when the
// window crosses that width, so a long press on a phone scrolls instead of starting a drag.
window.setlistBuilder = (function () {
    let watcher = null;

    return {
        watchDragging: function (dotNetReference) {
            this.unwatchDragging();
            const query = window.matchMedia('(min-width: 768px)');
            const onChange = function (event) {
                dotNetReference.invokeMethodAsync('OnDraggingEnabledChanged', event.matches);
            };
            query.addEventListener('change', onChange);
            watcher = { query: query, onChange: onChange };
            return query.matches;
        },
        unwatchDragging: function () {
            if (!watcher) return;
            watcher.query.removeEventListener('change', watcher.onChange);
            watcher = null;
        }
    };
})();
