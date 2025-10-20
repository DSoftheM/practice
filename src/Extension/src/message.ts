export type Message = {
  type: "DOWNLOAD"
  mediaInfo: {
    src: string
    type: "video" | "audio"
  }
}
