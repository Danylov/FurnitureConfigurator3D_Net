// Behavior of the demo page (index.html). Plain JavaScript without frameworks or a build step.
// The page only calls the API on the same address and shows its answers.
// Data from the API is put on the page only with textContent / createElement, never with innerHTML (protection from XSS).
// On opening, the catalog, the sandbox and the reports are loaded at once, without a click.

'use strict';

// ===== Common functions =====

// Sends a request to the API and returns { ok, status, data, elapsedMs }.
// data is the parsed JSON when the answer is JSON, otherwise its text; elapsedMs is measured with performance.now().
// A network error gives { ok: false, status: 0, data: { title: 'Network error' }, elapsedMs }.
// Every call is shown in the "Last request" block (showStatus).
// The type comment below tells the IDE that body is optional (GET and DELETE send no data) and that data can be
// anything (each endpoint returns its own DTO), so the callers can describe the fields of the answer they expect.
/**
 * @param {string} method
 * @param {string} path
 * @param {object} [body]
 * @returns {Promise<{ok: boolean, status: number, data: any, elapsedMs: number}>}
 */
async function api(method, path, body) {
    // Remember the start time to measure how long the request takes.
    const start = performance.now();
    let result;
    try {
        // Request settings: the HTTP method (GET, POST, DELETE ...) and the headers.
        const options = { method, headers: {} };
        // A request with data (POST) sends it as JSON in the request body.
        if (body !== undefined) {
            options.headers['Content-Type'] = 'application/json';
            options.body = JSON.stringify(body);
        }
        // Send the request to the API (same address as the page) and wait for the answer.
        const response = await fetch(path, options);
        // Read the answer: as an object if the server sent JSON, otherwise as plain text.
        const contentType = response.headers.get('Content-Type') || '';
        const data = contentType.includes('json') ? await response.json() : await response.text();
        // ok is true for statuses 200-299 (success), false for errors such as 400 or 404.
        result = { ok: response.ok, status: response.status, data, elapsedMs: performance.now() - start };
    } catch {
        // The server could not be reached at all (it is stopped or the network is down): status 0.
        result = { ok: false, status: 0, data: { title: 'Network error' }, elapsedMs: performance.now() - start };
    }
    // Show this request and its answer in the "Last request" block at the bottom of the page.
    showStatus(method, path, result);
    return result;
}

// Shows the last request: "GET /path -> 200 (35 ms)" in #status and the answer as formatted JSON in #raw-json.
function showStatus(method, path, result) {
    document.getElementById('status').textContent =
        `${method} ${path} -> ${result.status} (${Math.round(result.elapsedMs)} ms)`;
    document.getElementById('raw-json').textContent = JSON.stringify(result.data, null, 2);
}

// Creates a DOM element: props are copied to it (e.g. className, textContent, value),
// children are strings (added as text, never as HTML) or other nodes.
function el(tag, props, ...children) {
    const element = document.createElement(tag);
    Object.assign(element, props);
    element.append(...children);
    return element;
}

// Fills the container with a table. columns: [{ key, title, format? }]; format(row) builds the cell text,
// otherwise row[key] is shown. An empty list gives the grey text "No data".
function renderTable(container, columns, rows) {
    container.replaceChildren();
    if (rows.length === 0) {
        container.append(el('p', { className: 'muted' }, 'No data'));
        return;
    }
    const head = el('tr', {}, ...columns.map(c => el('th', {}, c.title)));
    const bodyRows = rows.map(row =>
        el('tr', {}, ...columns.map(c => el('td', {}, String(c.format ? c.format(row) : row[c.key])))));
    container.append(el('table', {}, el('thead', {}, head), el('tbody', {}, ...bodyRows)));
}

// Fills the container with "label — value" pairs as a two-column table. pairs: [[label, value]].
function renderKeyValues(container, pairs) {
    container.replaceChildren(el('table', {}, el('tbody', {},
        ...pairs.map(([label, value]) => el('tr', {}, el('th', {}, label), el('td', {}, String(value)))))));
}

// Shows an error answer in the container: the title in bold, the detail and,
// for a validation error (data.errors), the list "field: message".
function showProblem(container, result) {
    const data = typeof result.data === 'object' && result.data !== null ? result.data : { title: String(result.data) };
    const box = el('div', { className: 'error' }, el('strong', {}, data.title || `Error ${result.status}`));
    if (data.detail) {
        box.append(el('p', {}, data.detail));
    }
    if (data.errors) {
        const list = Object.entries(data.errors).flatMap(([field, messages]) =>
            messages.map(message => el('li', {}, `${field}: ${message}`)));
        box.append(el('ul', {}, ...list));
    }
    container.replaceChildren(box);
}

// Fills a <select> with options: valueOf(item) gives the option value, labelOf(item) its text.
function fillSelect(select, items, valueOf, labelOf) {
    select.replaceChildren(...items.map(item => el('option', { value: valueOf(item) }, labelOf(item))));
}

// ===== Catalog =====

// Fills the category list: "All categories" first, then the categories from GET /api/catalog/categories.
async function loadCategories() {
    const result = await api('GET', '/api/catalog/categories');
    const select = document.getElementById('catalog-category');
    const all = { id: '', name: 'All categories' };
    fillSelect(select, result.ok ? [all, ...result.data] : [all], c => c.id, c => c.name);
}

// Searches the catalog with the filters of the form; only filled fields are sent as query parameters.
async function searchCatalog() {
    const params = new URLSearchParams();
    const filters = {
        categoryId: document.getElementById('catalog-category').value,
        minPrice: document.getElementById('min-price').value,
        maxPrice: document.getElementById('max-price').value,
        search: document.getElementById('search').value.trim(),
    };
    for (const [name, value] of Object.entries(filters)) {
        if (value !== '') {
            params.append(name, value);
        }
    }
    const query = params.toString();
    const result = await api('GET', query ? `/api/catalog?${query}` : '/api/catalog');
    const container = document.getElementById('catalog-table');
    if (!result.ok) {
        showProblem(container, result);
        return;
    }
    renderTable(container, [
        { key: 'id', title: 'Id' },
        { key: 'name', title: 'Name' },
        { key: 'categoryName', title: 'Category' },
        { key: 'price', title: 'Price', format: r => r.price.toFixed(2) },
        { key: 'size', title: 'Size (W×D×H, m)', format: r => `${r.width} × ${r.depth} × ${r.height}` },
        { key: 'kind', title: 'Kind' },
    ], result.data);
}

// ===== Layout sandbox =====

// Items of the layout shown in the sandbox (used by the move form and the presets).
let currentItems = [];

// Fills the layout list from GET /api/layouts ("#1 Demo room (4 items)") and shows the chosen layout
// (the first one when the page opens).
async function loadLayouts() {
    const result = await api('GET', '/api/layouts');
    const select = document.getElementById('layout-select');
    if (!result.ok) {
        showProblem(document.getElementById('layout-items'), result);
        return;
    }
    const chosen = select.value;
    fillSelect(select, result.data, l => l.id, l => `#${l.id} ${l.name} (${l.itemCount} items)`);
    // Keep the chosen layout after a reload (e.g. after adding an item); on the first load the first one is selected.
    if (result.data.some(l => String(l.id) === chosen)) {
        select.value = chosen;
    }
    await loadLayout();
}

// Shows the items of the selected layout (GET /api/layouts/{id}) and fills the item list of the move form;
// the item chosen in the move form stays chosen if it is still there.
async function loadLayout() {
    const layoutId = document.getElementById('layout-select').value;
    const container = document.getElementById('layout-items');
    if (!layoutId) {
        container.replaceChildren(el('p', { className: 'muted' }, 'No layouts'));
        return;
    }
    const result = await api('GET', `/api/layouts/${layoutId}`);
    if (!result.ok) {
        showProblem(container, result);
        return;
    }
    currentItems = result.data.items;
    renderTable(container, [
        { key: 'id', title: 'Id' },
        { key: 'catalogItemName', title: 'Item' },
        { key: 'kind', title: 'Kind' },
        { key: 'x', title: 'X', format: r => r.x.toFixed(2) },
        { key: 'z', title: 'Z', format: r => r.z.toFixed(2) },
        { key: 'rotationYDegrees', title: 'Rotation (°)', format: r => Math.round(r.rotationYDegrees) },
    ], currentItems);

    const moveItem = document.getElementById('move-item');
    const chosen = moveItem.value;
    fillSelect(moveItem, currentItems, i => i.id, i => `#${i.id} ${i.catalogItemName}`);
    if (currentItems.some(i => String(i.id) === chosen)) {
        moveItem.value = chosen;
    }
}

// Moves the chosen item to (x, z) of the form. The final position is computed by the server
// (snapping to a wall, pushing out of other items, keeping inside the room); the page only shows it.
async function moveItem() {
    const layoutId = document.getElementById('layout-select').value;
    const itemId = document.getElementById('move-item').value;
    const container = document.getElementById('move-result');
    const body = {
        x: Number(document.getElementById('move-x').value),
        z: Number(document.getElementById('move-z').value),
    };
    const result = await api('POST', `/api/layouts/${layoutId}/items/${itemId}/move`, body);
    if (!result.ok) {
        showProblem(container, result);
        return;
    }
    // The answer is MoveResultDto in JSON; the type comment lists its fields for the IDE, which cannot see the C# record.
    /** @type {{itemId: number, x: number, z: number, rotationYDegrees: number, snapped: boolean, pushedByCollision: boolean}} */
    const r = result.data;
    renderKeyValues(container, [
        ['Final position', `(${r.x.toFixed(2)}, ${r.z.toFixed(2)})`],
        ['Rotation (°)', Math.round(r.rotationYDegrees)],
        ['Snapped to wall', r.snapped ? 'Yes' : 'No'],
        ['Pushed by collision', r.pushedByCollision ? 'Yes' : 'No'],
    ]);
    await loadLayout();
}

// Preset: chooses the first item of the given kind, puts the target into the form and sends it.
// Only the target is set here; where the item ends up is decided by the server.
function runPreset(kind, x, z) {
    const item = currentItems.find(i => i.kind === kind);
    if (!item) {
        showProblem(document.getElementById('move-result'), { status: 0, data: { title: `No ${kind} in this layout` } });
        return;
    }
    document.getElementById('move-item').value = item.id;
    document.getElementById('move-x').value = x;
    document.getElementById('move-z').value = z;
    document.getElementById('move-form').requestSubmit();
}

// Fills the product list of the "Add item" form with the whole catalog (GET /api/catalog), e.g. "Oak chair (chair)".
async function loadProducts() {
    const result = await api('GET', '/api/catalog');
    if (result.ok) {
        fillSelect(document.getElementById('add-item-catalog'), result.data, p => p.id, p => `${p.name} (${p.kind})`);
    }
}

// Adds the chosen product to the selected layout at (X, Z) with POST /api/layouts/{id}/items.
// The server checks the request: a point outside the room or a full layout is refused, and the error is shown here.
// On success the layout is shown again with the new item (and the item count in the layout list is updated).
async function addItem() {
    const layoutId = document.getElementById('layout-select').value;
    const container = document.getElementById('add-item-result');
    const body = {
        catalogItemId: Number(document.getElementById('add-item-catalog').value),
        x: Number(document.getElementById('add-item-x').value),
        z: Number(document.getElementById('add-item-z').value),
    };
    const result = await api('POST', `/api/layouts/${layoutId}/items`, body);
    if (!result.ok) {
        showProblem(container, result);
        return;
    }
    // The answer is PlacedItemDto in JSON; the type comment lists its fields for the IDE, which cannot see the C# record.
    /** @type {{id: number, catalogItemId: number, catalogItemName: string, kind: string, x: number, z: number, rotationYDegrees: number}} */
    const item = result.data;
    container.replaceChildren(el('div', { className: 'ok' },
        `Added #${item.id} ${item.catalogItemName} at (${item.x.toFixed(2)}, ${item.z.toFixed(2)}).`));
    await loadLayouts();
}

// Puts the demo layout back to its initial state (POST /api/layouts/demo/reset), then shows it in the sandbox,
// so the presets can be tried again without any console commands.
async function resetDemoLayout() {
    const container = document.getElementById('move-result');
    const result = await api('POST', '/api/layouts/demo/reset');
    if (!result.ok) {
        showProblem(container, result);
        return;
    }
    await loadLayouts();
    document.getElementById('layout-select').value = result.data.id;
    await loadLayout();
    container.replaceChildren(el('div', { className: 'ok' }, 'The demo layout is back to its initial state.'));
}

// ===== Reports =====

// Shows the price statistics of every category (GET /api/reports/price-by-category): item count, min, max and average price.
async function loadPriceReport() {
    const result = await api('GET', '/api/reports/price-by-category');
    const container = document.getElementById('price-report-result');
    if (!result.ok) {
        showProblem(container, result);
        return;
    }
    renderTable(container, [
        { key: 'categoryName', title: 'Category' },
        { key: 'itemCount', title: 'Items' },
        { key: 'minPrice', title: 'Min', format: r => r.minPrice.toFixed(2) },
        { key: 'maxPrice', title: 'Max', format: r => r.maxPrice.toFixed(2) },
        { key: 'avgPrice', title: 'Avg', format: r => r.avgPrice.toFixed(2) },
    ], result.data);
}

// Shows the item count and total cost of every layout (GET /api/reports/layout-cost, read by the server from the SQL view).
async function loadCostReport() {
    const result = await api('GET', '/api/reports/layout-cost');
    const container = document.getElementById('cost-report-result');
    if (!result.ok) {
        showProblem(container, result);
        return;
    }
    renderTable(container, [
        { key: 'layoutName', title: 'Layout' },
        { key: 'itemCount', title: 'Items' },
        { key: 'totalCost', title: 'Total cost', format: r => r.totalCost.toFixed(2) },
    ], result.data);
}

// ===== Start =====

// Connects the forms and buttons and loads the catalog, the product list, the sandbox and the reports when the page opens.
async function start() {
    document.getElementById('catalog-form').addEventListener('submit', event => {
        event.preventDefault();
        searchCatalog();
    });
    document.getElementById('layout-select').addEventListener('change', () => loadLayout());
    document.getElementById('move-form').addEventListener('submit', event => {
        event.preventDefault();
        moveItem();
    });
    document.getElementById('btn-preset-wall').addEventListener('click', () => runPreset('table', 3, 4.5));
    document.getElementById('btn-preset-push').addEventListener('click', () => runPreset('chair', 2.4, 2.5));
    document.getElementById('btn-reset-demo').addEventListener('click', () => resetDemoLayout());
    document.getElementById('add-item-form').addEventListener('submit', event => {
        event.preventDefault();
        addItem();
    });
    document.getElementById('btn-price-report').addEventListener('click', () => loadPriceReport());
    document.getElementById('btn-cost-report').addEventListener('click', () => loadCostReport());

    await loadCategories();
    await searchCatalog();
    await loadProducts();
    await loadLayouts();
    await loadPriceReport();
    await loadCostReport();
}

// Nothing waits for start: api() catches request errors itself, so the promise is dropped on purpose (void says so).
void start();
