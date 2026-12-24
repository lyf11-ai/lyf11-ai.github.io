/* 私信表单：填了 ENDPOINT 就 POST 到表单服务，留空则调起邮件客户端。 */
(function () {
  "use strict";

  /* 金数据表单链接，例如 "https://jinshuju.net/f/xxxxxx"。
     填了就把本地表单换成嵌入的金数据表单；留空则用下面的 ENDPOINT 或邮件客户端。 */
  var EMBED_URL = "https://ixasedyt.jsjform.com/f/PfufOb";
  var ENDPOINT = ""; // 例如 "https://formspree.io/f/xxxxxxx"；留空 = 用本机邮件客户端
  var MAIL_TO = "18313603991@163.com";

  var form = document.querySelector("[data-contact-form]");
  if (!form) return;

  var note = document.querySelector("[data-form-note]");
  var embed = document.querySelector("[data-form-embed]");
  var status = form.querySelector("[data-form-status]");
  var counter = form.querySelector("[data-char-count]");
  var textarea = form.querySelector("[name=message]");
  var submit = form.querySelector("[type=submit]");

  if (EMBED_URL && embed) {
    var frame = document.createElement("iframe");
    frame.src = EMBED_URL;
    frame.title = "私信表单";
    frame.loading = "lazy";
    embed.appendChild(frame);
    embed.hidden = false;
    form.hidden = true;
    if (note) {
      note.textContent = "在下面的表单里填写，提交后会直接通知到我，我回信到你留的邮箱。";
    }
    return;
  }

  if (ENDPOINT && note) {
    note.textContent = "填好下面几项点发送，内容会直接送到我的邮箱，我回信到你填的地址。";
  }

  function setStatus(text, ok) {
    status.textContent = text;
    status.setAttribute("data-state", ok ? "ok" : "error");
    status.hidden = false;
  }

  function updateCount() {
    counter.textContent = textarea.value.length + " / 1000";
  }

  updateCount();
  textarea.addEventListener("input", updateCount);

  form.addEventListener("submit", function (event) {
    event.preventDefault();

    var name = form.elements.name.value.trim();
    var email = form.elements.email.value.trim();
    var topic = form.elements.topic.value;
    var message = textarea.value.trim();

    if (!/^[^\s@]+@[^\s@]+\.[^\s@]{2,}$/.test(email)) {
      setStatus("邮箱格式好像不对，检查一下再发。", false);
      form.elements.email.focus();
      return;
    }

    if (message.length < 10) {
      setStatus("内容太短了，至少写 10 个字，方便我判断。", false);
      textarea.focus();
      return;
    }

    if (!ENDPOINT) {
      var subject = "【网站私信】" + topic + (name ? " · " + name : "");
      var body = "来自：" + (name || "未署名") +
        "\n邮箱：" + email +
        "\n主题：" + topic +
        "\n\n" + message;
      window.location.href = "mailto:" + MAIL_TO +
        "?subject=" + encodeURIComponent(subject) +
        "&body=" + encodeURIComponent(body);
      setStatus("已打开邮件客户端，确认内容后点「发送」即可。", true);
      return;
    }

    submit.disabled = true;
    submit.textContent = "发送中…";

    fetch(ENDPOINT, {
      method: "POST",
      headers: { "Content-Type": "application/json", Accept: "application/json" },
      body: JSON.stringify({ name: name, email: email, topic: topic, message: message })
    })
      .then(function (res) {
        if (!res.ok) throw new Error("HTTP " + res.status);
        form.reset();
        updateCount();
        setStatus("已收到，我会尽快回复到你的邮箱。", true);
      })
      .catch(function () {
        setStatus("没发出去，可能是网络问题；也可以直接发邮件到 " + MAIL_TO + "。", false);
      })
      .then(function () {
        submit.disabled = false;
        submit.textContent = "发送私信";
      });
  });
})();
