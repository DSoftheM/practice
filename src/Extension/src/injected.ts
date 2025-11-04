import { CreateDownloadLogDto } from "./api-provider"

document.addEventListener("video_download", async (event: any) => {
  const { src, fileName = "video.mp4", tokens } = event.detail
  console.log(`Injected script received download request for video from ${src}`)

  const CHUNK_SIZE = 1024 * 1024 * 1 // 1 MB per chunk
  const blobs: BlobPart[] = []
  let start = 0
  let total = 0
  let fetched = 0

  const headResponse = await fetch(src, { headers: { Range: "bytes=0-" } })
  const contentRange = headResponse.headers.get("Content-Range")!

  total = parseInt(contentRange.split("/")[1])
  console.log(`Total file size: ${total} bytes`)

  const { result } = await getLogDownload(tokens, {
    fileName,
    fileSizeBytes: total,
    mediaType: "video",
    source: "chrome_extension",
    telegramDialog: "",
    telegramMessageId: 1,
  })

  if (!result) {
    alert(`You should log in on the "options" page`)
    return
  }

  if (result !== DownloadResult.Allowed) {
    alert(`Exceeded limit. Result = ${result}`)
    return
  }

  while (start < total) {
    const end = Math.min(start + CHUNK_SIZE - 1, total - 1)
    console.log(`Fetching bytes ${start}-${end}`)

    const response = await fetch(src, {
      headers: { Range: `bytes=${start}-${end}` },
    })

    if (![200, 206].includes(response.status)) {
      console.error(`Unexpected response status ${response.status}`)
      break
    }

    const blob = await response.blob()
    blobs.push(blob)
    fetched += blob.size
    console.log(`Progress: ${((fetched / total) * 100).toFixed(1)}%`)

    start += CHUNK_SIZE
  }

  const finalBlob = new Blob(blobs, { type: "video/mp4" })
  console.log(`Download complete, total size: ${finalBlob.size} bytes`)
  saveBlob(finalBlob, fileName)
})

function saveBlob(blob: Blob, filename: string) {
  const url = URL.createObjectURL(blob)
  const a = document.createElement("a")
  a.href = url
  a.download = filename
  document.body.appendChild(a)
  a.click()
  a.remove()
  URL.revokeObjectURL(url)
}

export type Tokens = {
  accessToken: string
  refreshToken: string
}

export function getLogDownload(tokens: Tokens, log: CreateDownloadLogDto): Promise<{ result: DownloadResult }> {
  return fetch("http://localhost:5138/api/downloads/log", {
    method: "POST",
    headers: {
      "Content-Type": "application/json",
      Authorization: `Bearer ${tokens.accessToken}`,
    },
    body: JSON.stringify(log),
  }).then((res) => res.json())
}

enum DownloadResult {
  Allowed = "Allowed",
  DeniedLimit = "DeniedLimit",
  DeniedNoSub = "DeniedNoSub",
  Error = "Error",
}
