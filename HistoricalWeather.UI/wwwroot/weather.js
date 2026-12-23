const results = document.querySelector("#results");
const body = results.querySelector("tbody");
const sort = document.querySelector("#sort");
const errorMessage = document.querySelector("#error");
let entries = [];
let ascending = true;

function renderRows() {
    entries.sort((a, b) => ascending ? a.date.localeCompare(b.date) : b.date.localeCompare(a.date));
    sort.parentElement.setAttribute("aria-sort", ascending ? "ascending" : "descending");
    sort.querySelector("span").textContent = ascending ? "↑" : "↓";
    body.replaceChildren();

    for (const entry of entries) {
        const row = body.insertRow();
        const date = row.insertCell();
        date.className = "text-start text-nowrap fw-semibold";
        date.textContent = entry.date;
        for (const value of [entry.minTemperatureC, entry.maxTemperatureC, entry.precipitationMm]) {
            row.insertCell().textContent = value ?? "—";
        }

        if (entry.error) {
            const message = body.insertRow().insertCell();
            message.colSpan = 4;
            message.className = entry.status === "warning" ? "table-warning text-start" : "table-danger text-start";
            message.textContent = entry.date + ": " + entry.error;
        }
    }
}

sort.addEventListener("click", () => {
    ascending = !ascending;
    renderRows();
});

async function loadWeather() {
    try {
        const response = await fetch(document.querySelector("main").dataset.url);
        const data = await response.json();
        if (!response.ok || data.error) {
            errorMessage.textContent = data.error || "The weather API returned an error.";
            errorMessage.hidden = false;
            if (!response.ok) return;
        }

        entries = data.entries;
        renderRows();
        results.hidden = entries.length === 0;
        document.querySelector("#empty").hidden = entries.length > 0 || !!data.error;

        const invalid = document.querySelector("#invalid");
        for (const item of data.invalidDates) {
            const li = document.createElement("li");
            li.textContent = `Line ${item.lineNumber}: ${item.input || "(blank)"} — ${item.error}`;
            invalid.querySelector("ul").append(li);
        }
        invalid.hidden = data.invalidDates.length === 0;
    } catch {
        errorMessage.textContent = "Could not load weather data. Check that the weather API is running and reload the page.";
        errorMessage.hidden = false;
    } finally {
        document.querySelector("#loading").hidden = true;
    }
}

loadWeather();
