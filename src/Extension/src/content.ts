import debounce from "lodash.debounce"
// import { getProfileResponse } from "./api-provider"

function getProfileResponse() {
  return fetch("http://localhost:5138/api/profile")
}

const processVideo = debounce(_processVideo, 300)

let messagesLayout: HTMLElement = null!

const checkMessagesLayout = setInterval(() => {
  messagesLayout = document.querySelector(".messages-layout")! || document.querySelector(".chat")!
  if (messagesLayout) {
    start()
    clearInterval(checkMessagesLayout)
  }
}, 200)

inject()

function start() {
  const processedVideos = new Set<HTMLVideoElement>()

  console.log("Tweb extension has started")

  const observer = new MutationObserver((mutations) => {
    mutations.forEach((mutation) => {
      mutation.addedNodes.forEach((node) => {
        if (!messagesLayout.contains(node)) return
        if (!(node instanceof HTMLVideoElement || node instanceof HTMLAudioElement)) return
        const src = node.src || node.querySelector("source")?.src
        if (!src) {
          console.warn(`Element has no source`, node)
          return
        }

        if (node instanceof HTMLVideoElement && !processedVideos.has(node)) {
          console.log(`Found new video: ${node.src}`, node)
          processedVideos.add(node)
          processVideo(node)
        }
      })
    })
  })

  observer.observe(document.body, { childList: true, subtree: true })
}

function _processVideo(videoElement: HTMLVideoElement) {
  console.log(`Found new video: ${videoElement.src}`, videoElement)

  const src = (videoElement.src || videoElement.querySelector("source")?.src)!

  videoElement.parentElement?.parentElement?.appendChild(createDownloadVideoButton(src))
}

function inject() {
  const script = document.createElement("script")
  script.src = chrome.runtime.getURL("src/injected.js")
  document.head.appendChild(script)
  script.onload = script.remove
}

function createDownloadVideoButton(src: string) {
  const button = document.createElement("button")
  button.innerText = `Download Video`
  button.classList.add(prefix(`download-video-button`))

  button.addEventListener("click", async () => {
    chrome.storage.local.get(["accessToken", "refreshToken"], (tokens) => {
      if (tokens) {
        const ev = new CustomEvent("video_download", { detail: { src, tokens } })
        document.dispatchEvent(ev)
      } else {
        alert("Go to the options page and log in")
      }
    })
  })
  return button
}

function prefix(str: string) {
  return `tweb_${str}`
}
