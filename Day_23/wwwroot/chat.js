const text = document.querySelector("#text");
const answer = document.querySelector("#answer");

document.querySelector("#form").addEventListener("submit", async event => {
  event.preventDefault();
  answer.textContent = "Thinking...";

  const res = await fetch("/chat", {
    method: "POST",
    headers: { "Content-Type": "application/json" },
    body: JSON.stringify({ text: text.value })
  });

  const data = await res.json();
  answer.textContent = data.answer;
});
