// Save as server.js and run: node server.js
import http from "http"

const server = http.createServer((req, res) => {
  console.log(`\n📨 ${new Date().toISOString()} - ${req.method} ${req.url}`)
  console.log("📋 Headers:", req.headers)

  // Enable CORS
  res.setHeader("Access-Control-Allow-Origin", "*")
  res.setHeader("Access-Control-Allow-Headers", "*")
  res.setHeader("Content-Type", "application/json")

  const response = {
    success: true,
    method: req.method,
    url: req.url,
    headers: req.headers,
    host: req.headers.host,
    timestamp: new Date().toISOString(),
    yourIP: req.headers["x-forwarded-for"] || req.socket.remoteAddress,
  }

  res.end(JSON.stringify(response, null, 2))
})

fetch("https://web.telegram.org/a/progressive/document5454241950590859835", {
  headers: {
    range: "bytes=0-",
    host: "web.telegram.org",
    origin: "https://web.telegram.org",
  },
})
  .then((data) => data.text())
  .then(console.log)

server.listen(3000, () => {
  console.log("🔍 Debug server listening on http://localhost:3000")
  console.log("💡 Test with: curl http://localhost:3000/any-path")
})
