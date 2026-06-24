const form = document.querySelector("#contactForm");
const message = document.querySelector("#message");

form.addEventListener("submit", async (event) => {
  event.preventDefault();
  message.textContent = "";

  const formData = new FormData(form);
  const contact = Object.fromEntries(formData.entries());

  const response = await fetch("/api/contacts", {
    method: "POST",
    headers: {
      "Content-Type": "application/json"
    },
    body: JSON.stringify(contact)
  });

  if (!response.ok) {
    message.textContent = "Could not save this contact.";
    return;
  }

  message.textContent = "Contact saved.";
  window.setTimeout(() => window.location.reload(), 350);
});
