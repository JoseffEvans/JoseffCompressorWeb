var currentFilePath;
var videoSource = document.getElementById("videoSource");
var video = videoSource.parentElement;
video.addEventListener('loadedmetadata', () => {
    console.log(`Vid length ${video.duration}`);
    fromRange.max = `${video.duration}`;
    fromRange.value = `0`;
    toRange.max = `${video.duration}`;
    toRange.value = `${video.duration}`;
    updateSelectedTimes();
});
var fileUriInput = document.getElementById("fileUri");
fileUriInput.addEventListener("change", updateVideo);
var nextButton = document.getElementById("next");
nextButton.addEventListener("click", next);
var prevButton = document.getElementById("prev");
prevButton.addEventListener("click", prev);
var queueDiv = document.getElementById("queue");
var bitrateInput = document.getElementById("bitrateInput");
var bitrateSlider = document.getElementById("bitrateSlider");
bitrateSlider.addEventListener("input", () => {
    bitrateInput.value = bitrateSlider.value;
});
bitrateInput.addEventListener("input", () => {
    bitrateSlider.value = bitrateInput.value;
});
bitrateInput.value = "2";
var fromRange = document.getElementById('fromRange');
var toRange = document.getElementById('toRange');
fromRange.addEventListener("input", () => {
    updateSelectedTimes();
});
toRange.addEventListener("input", () => {
    updateSelectedTimes();
});
var selectedTimes = document.getElementById('selectedTimes');
setInterval(getQueue, 1000);
function doThing() {
    var app = document.getElementById("app");
    app.innerText = "hello world 2";
}
function updateVideo() {
    currentFilePath = fileUriInput.value.replace(/^"|"$/g, '');
    console.log(`Updating video to URI: ${currentFilePath}`);
    videoSource.src = `/api/video?path=${encodeURIComponent(currentFilePath)}`;
    video.load();
    video.play();
}
async function next() {
    const response = await (await fetch(`/api/getNext?currentFile=${encodeURIComponent(currentFilePath)}`)).json();
    if (response.newUri) {
        fileUriInput.value = response.uri;
        updateVideo();
    }
}
async function prev() {
    const response = await (await fetch(`api/getPrev?currentFile=${encodeURIComponent(currentFilePath)}`)).json();
    if (response.newUri) {
        fileUriInput.value = response.uri;
        updateVideo();
    }
}
async function getQueue() {
    const response = await (await fetch(`api/getQueue`)).json();
    renderQueue(response);
}
async function sendTrimRequest() {
    var response = await (await fetch('api/addQueue', {
        method: "POST",
        headers: {
            'Content-Type': 'application/json'
        },
        body: JSON.stringify({
            filePath: currentFilePath,
            outName: "", // TODO Implement,
            bitRateMB: Number(bitrateInput.value),
            fromSeconds: Math.floor(Number(fromRange.value)),
            toSeconds: Math.floor(Number(toRange.value)),
            widthPx: -1 // TODO implement
        })
    })).json();
}
function renderQueue(queue) {
    queueDiv.innerHTML = queue.map(q => `
        <div class="queue-item">
            ${q.outName}
            ${q.from} - ${q.to}
        </div>
    `).join("\n");
}
function formatTime(seconds) {
    var mins = Math.floor(seconds / 60);
    var secs = Math.floor(seconds % 60);
    return `${String(mins).padStart(2, '0')}:${String(secs).padStart(2, '0')}`;
}
function updateSelectedTimes() {
    selectedTimes.innerText = `${formatTime(Number(fromRange.value))}-${formatTime(Number(toRange.value))}`;
}
doThing();
export {};
