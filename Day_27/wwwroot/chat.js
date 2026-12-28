const messages = document.querySelector("#messages");
const text = document.querySelector("#text");
const button = document.querySelector("#form button");

function add(who, message) {
  const bubble = document.createElement("div");
  bubble.className = who;
  bubble.textContent = message;
  messages.append(bubble);
  messages.scrollTop = messages.scrollHeight;
  return bubble;
}

document.querySelector("#form").addEventListener("submit", async event => {
  event.preventDefault();
  const question = text.value;
  text.value = "";
  add("you", question);
  const bubble = add("bot", "...");
  button.disabled = true;

  const res = await fetch("/chat", {
    method: "POST",
    headers: { "Content-Type": "application/json" },
    body: JSON.stringify({ text: question })
  });
  bubble.textContent = res.status == 429
    ? "You are very fast! Please wait one minute."
    : (await res.json()).answer;
  messages.scrollTop = messages.scrollHeight;
  button.disabled = false;
});

add("bot", "Hello! How can I help you today?");
