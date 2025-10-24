import debounce from "lodash.debounce"
import { Message } from "./message"

const processVideo = debounce(_processVideo, 300)
const processAudio = debounce(_processAudio, 300)

let messagesLayout: HTMLElement = null!

const checkMessagesLayout = setInterval(() => {
  messagesLayout = document.querySelector(".messages-layout")! || document.querySelector(".chat")!
  if (messagesLayout) {
    start()
    clearInterval(checkMessagesLayout)
  }
}, 200)

function start() {
  const processedVideos = new Set<HTMLVideoElement>()
  const processedAudios = new Set<HTMLAudioElement>()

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

        if (node instanceof HTMLAudioElement && !processedAudios.has(node)) {
          console.log(`Found new audio: ${node.src}`, node)
          processedAudios.add(node)
          processAudio(node)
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

function _processAudio(audioElement: HTMLAudioElement) {
  console.log(`Found new audio: ${audioElement.src}`, audioElement)

  const src = (audioElement.src || audioElement.querySelector("source")?.src)!

  audioElement.parentElement?.parentElement?.appendChild(createDownloadAudioButton(src))
}

function createDownloadVideoButton(src: string) {
  const button = document.createElement("button")
  button.innerText = `Download Video`
  button.classList.add(prefix(`download-video-button`))
  button.addEventListener("click", () => {
    console.log(`Downloading video from ${src}`)
    const message: Message = { type: "DOWNLOAD", mediaInfo: { src, type: "video" } }

    fetch("https://web.telegram.org/a/progressive/document5454241950590859835", {
      headers: { Range: "bytes=0-" },
      credentials: "include",
    })
  })
  return button
}

function createDownloadAudioButton(src: string) {
  const button = document.createElement("button")
  button.innerText = `Download Audio`
  button.classList.add(prefix(`download-audio-button`))
  button.addEventListener("click", () => {
    console.log(`Downloading audio from ${src}`)
    const message: Message = { type: "DOWNLOAD", mediaInfo: { src, type: "audio" } }
    chrome.runtime.sendMessage(message)
  })
  return button
}

function prefix(str: string) {
  return `tweb_${str}`
}

chrome.runtime.onMessage.addListener((msg) => {
  if (msg.type === "FETCH_BLOB") {
    fetch(msg.src)
      .then((r) => r.blob())
      .then((blob) => {
        chrome.runtime.sendMessage({
          type: "BLOB_READY",
          blobData: URL.createObjectURL(blob),
          originalType: msg.mediaType,
        })
      })
  }
})
