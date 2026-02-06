let recognition;
let dotNetHelper;
let isRecording = false;

window.startSpeechRecognition = (dotNetObjRef) => {
    if (isRecording) return;

    dotNetHelper = dotNetObjRef;

    const SpeechRecognition =
        window.SpeechRecognition || window.webkitSpeechRecognition;

    if (!SpeechRecognition) {
        alert("Speech recognition not supported in this browser.");
        return;
    }

    recognition = new SpeechRecognition();
    recognition.lang = "en-US";
    recognition.interimResults = false;
    recognition.continuous = true;

    recognition.onstart = () => {
        isRecording = true;
        dotNetHelper.invokeMethodAsync("OnSpeechStart");
    };

    recognition.onresult = (event) => {
        let transcript = "";
        for (let i = event.resultIndex; i < event.results.length; i++) {
            transcript += event.results[i][0].transcript + " ";
        }
        dotNetHelper.invokeMethodAsync("OnSpeechRecognized", transcript.trim());
    };

    recognition.onerror = () => {
        window.stopSpeechRecognition();
    };

    recognition.start();
};

window.stopSpeechRecognition = () => {
    if (recognition && isRecording) {
        recognition.stop();
        isRecording = false;
        dotNetHelper.invokeMethodAsync("OnSpeechStop");
    }
};