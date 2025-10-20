import debounce from "lodash.debounce"

const processVideo = debounce(_processVideo, 300)
const processAudio = debounce(_processAudio, 300)

const messagesLayout = document.querySelector(".messages-layout")!

const processedVideos = new Set<HTMLVideoElement>()
const processedAudios = new Set<HTMLAudioElement>()

const observer = new MutationObserver((mutations) => {
  mutations.forEach((mutation) => {
    mutation.addedNodes.forEach((node) => {
      if (!messagesLayout.contains(node)) return

      if (node instanceof HTMLVideoElement && !processedVideos.has(node)) {
        const src = node.src || node.querySelector("source")?.src
        if (!src) {
          console.warn(`Video has no source`, node)
          return
        }
        console.log(`Found new video: ${node.src}`, node)
        processedVideos.add(node)
        processVideo(node)
      }

      if (node instanceof HTMLAudioElement && !processedAudios.has(node)) {
        const src = node.src || node.querySelector("source")?.src
        if (!src) {
          console.warn(`Audio has no source`, node)
          return
        }
        console.log(`Found new audio: ${node.src}`, node)
        processedAudios.add(node)
        processAudio(node)
      }
    })
  })
})

observer.observe(document.body, { childList: true, subtree: true })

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
    chrome.runtime.sendMessage({ type: "DOWNLOAD", mediaInfo: { src, type: "video" } })
  })
  return button
}

function createDownloadAudioButton(src: string) {
  const button = document.createElement("button")
  button.innerText = `Download Audio`
  button.classList.add(prefix(`download-audio-button`))
  button.addEventListener("click", () => {
    console.log(`Downloading audio from ${src}`)
    chrome.runtime.sendMessage({ type: "DOWNLOAD", mediaInfo: { src, type: "audio" } })
  })
  return button
}

function prefix(str: string) {
  return `tweb_${str}`
}
