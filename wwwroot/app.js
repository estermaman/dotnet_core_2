const API_BASE = (window.API_BASE_URL || "").replace(/\/+$/, "");
const apiUrl = (path) => `${API_BASE}${path}`;

const booksList = document.querySelector("#books-list");
const bookForm = document.querySelector("#book-form");
const statusMessage = document.querySelector("#status-message");
const refreshButton = document.querySelector("#refresh-button");
const bookIdInput = document.querySelector("#book-id");
const formHeading = document.querySelector("#add-book-heading");
const submitBookButton = document.querySelector("#submit-book-button");
const cancelEditButton = document.querySelector("#cancel-edit-button");
let editingBookId = null;

function showStatus(message, isError = false) {
    statusMessage.textContent = message;
    statusMessage.classList.toggle("error", isError);
}

function getBookValue(book, camelCaseName, pascalCaseName) {
    return book[camelCaseName] ?? book[pascalCaseName] ?? "";
}

async function loadBooks() {
    booksList.replaceChildren();

    try {
        const response = await fetch("/api/books", {
            headers: { Accept: "application/json" }
        });

        if (!response.ok) {
            throw new Error(`השרת החזיר שגיאה (${response.status}).`);
        }

        const books = await response.json();
        if (!Array.isArray(books)) {
            throw new Error("השרת החזיר נתונים בפורמט לא צפוי.");
        }

        if (books.length === 0) {
            const emptyMessage = document.createElement("li");
            emptyMessage.textContent = "עדיין אין ספרים באוסף.";
            booksList.append(emptyMessage);
            return;
        }

        for (const book of books) {
            const item = document.createElement("li");
            item.className = "book-card";

            const title = document.createElement("h3");
            title.textContent = getBookValue(book, "title", "Title");

            const author = document.createElement("p");
            author.textContent = `מחבר/ת: ${getBookValue(book, "author", "Author")}`;

            const id = document.createElement("small");
            id.textContent = `מזהה: ${getBookValue(book, "id", "Id")}`;

            const actions = document.createElement("div");
            actions.className = "book-actions";

            const editButton = document.createElement("button");
            editButton.className = "secondary-button";
            editButton.type = "button";
            editButton.textContent = "עריכה";
            editButton.addEventListener("click", () => startEditing(book));

            const deleteButton = document.createElement("button");
            deleteButton.className = "delete-button";
            deleteButton.type = "button";
            deleteButton.textContent = "מחיקה";
            deleteButton.addEventListener("click", () => deleteBook(book));

            actions.append(editButton, deleteButton);
            item.append(title, author, id, actions);
            booksList.append(item);
        }
    } catch (error) {
        showStatus(`לא ניתן לטעון את הספרים. ${error.message}`, true);
    }
}

function startEditing(book) {
    editingBookId = Number(getBookValue(book, "id", "Id"));
    bookIdInput.value = String(editingBookId);
    bookIdInput.readOnly = true;
    document.querySelector("#book-title").value = getBookValue(book, "title", "Title");
    document.querySelector("#book-author").value = getBookValue(book, "author", "Author");
    formHeading.textContent = "עריכת ספר";
    submitBookButton.textContent = "שמירת שינויים";
    cancelEditButton.hidden = false;
    showStatus("");
    bookForm.scrollIntoView({ behavior: "smooth", block: "center" });
    document.querySelector("#book-title").focus();
}

function cancelEditing() {
    editingBookId = null;
    bookForm.reset();
    bookIdInput.readOnly = false;
    formHeading.textContent = "הוספת ספר";
    submitBookButton.textContent = "הוספת הספר";
    cancelEditButton.hidden = true;
}

async function deleteBook(book) {
    const id = Number(getBookValue(book, "id", "Id"));
    const title = getBookValue(book, "title", "Title");
    if (!window.confirm(`למחוק את הספר "${title}"?`)) {
        return;
    }

    try {
        const response = await fetch(`/api/books/${id}`, { method: "DELETE" });
        if (!response.ok) {
            const details = await response.text();
            throw new Error(details || `השרת החזיר שגיאה (${response.status}).`);
        }

        if (editingBookId === id) {
            cancelEditing();
        }

        showStatus("הספר נמחק בהצלחה.");
        await loadBooks();
    } catch (error) {
        showStatus(`לא ניתן למחוק את הספר. ${error.message}`, true);
    }
}

bookForm.addEventListener("submit", async (event) => {
    event.preventDefault();

    const formData = new FormData(bookForm);
    const book = {
        id: Number(formData.get("id")),
        title: String(formData.get("title")).trim(),
        author: String(formData.get("author")).trim()
    };

    if (!Number.isSafeInteger(book.id) || book.id < 1 || !book.title || !book.author) {
        showStatus("יש להזין מזהה חיובי, שם ספר ושם מחבר/ת.", true);
        return;
    }

    const isEditing = editingBookId !== null;

    try {
        const url = isEditing ? `/api/books/${editingBookId}` : "/api/books";
        const method = isEditing ? "PUT" : "POST";
        const response = await fetch(url, {
            method,
            headers: {
                Accept: "application/json",
                "Content-Type": "application/json"
            },
            body: JSON.stringify(book)
        });

        if (!response.ok) {
            const details = await response.text();
            throw new Error(details || `השרת החזיר שגיאה (${response.status}).`);
        }

        showStatus(isEditing ? "הפרטים עודכנו בהצלחה." : "הספר נוסף בהצלחה.");
        cancelEditing();
        await loadBooks();
    } catch (error) {
        const action = isEditing ? "לעדכן" : "להוסיף";
        showStatus(`לא ניתן ${action} את הספר. ${error.message}`, true);
    }
});

refreshButton.addEventListener("click", loadBooks);
cancelEditButton.addEventListener("click", cancelEditing);

loadBooks();
