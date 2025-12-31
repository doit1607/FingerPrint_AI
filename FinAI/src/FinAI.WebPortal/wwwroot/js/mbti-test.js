// MBTI Test - Load data from API
let mbtiQuestions = []; // Sẽ load từ API
let mbtiTypes = {}; // Sẽ load từ API nếu cần

// Test State
let currentQuestion = 0;
let answers = {};
let scores = { E: 0, I: 0, S: 0, N: 0, T: 0, F: 0, J: 0, P: 0 };
let startTime = null;
let timerInterval = null;
let sessionId = null;

// ✅ Load Questions from API
async function loadQuestionsFromAPI() {
    try {
        const response = await fetch('/MBTITest/GetQuestions');
        const result = await response.json();
        
        if (result.success && result.data) {
            // Convert API data to format compatible with existing code
            mbtiQuestions = result.data.map(q => ({
                id: q.questionId,
                text: q.questionText,
                dimension: q.questionCategory, // EI, SN, TF, JP
                answers: q.options.map(opt => opt.optionText),
                options: q.options // Keep full option data for submission
            }));
            
            console.log(`✅ Loaded ${mbtiQuestions.length} questions from database`);
            return true;
        } else {
            console.error('❌ Failed to load questions:', result.message);
            return false;
        }
    } catch (error) {
        console.error('❌ Error loading questions:', error);
        return false;
    }
}

// ✅ Load Personality Types from API (for fallback)
async function loadPersonalityTypesFromAPI() {
    try {
        const response = await fetch('/MBTITest/GetPersonalityTypes');
        const result = await response.json();
        
        if (result.success && result.data) {
            // Convert array to object keyed by typeCode
            mbtiTypes = {};
            result.data.forEach(type => {
                mbtiTypes[type.typeCode] = {
                    name: `${type.typeCode} - ${type.typeNickname}`,
                    description: type.description,
                    strengths: type.strengths,
                    weaknesses: type.weaknesses,
                    careers: type.careers,
                    workStyle: type.workStyle || []
                };
            });
            
            console.log(`✅ Loaded ${Object.keys(mbtiTypes).length} personality types`);
            return true;
        }
    } catch (error) {
        console.error('❌ Error loading personality types:', error);
        return false;
    }
}

// Initialize Test
async function initTest() {
    currentQuestion = 0;
    answers = {};
    scores = { E: 0, I: 0, S: 0, N: 0, T: 0, F: 0, J: 0, P: 0 };

    // Hide result section
    document.getElementById('resultSection').style.display = 'none';
    document.getElementById('test').scrollIntoView({ behavior: 'smooth' });

    if (mbtiQuestions.length === 0) {
        const loaded = await loadQuestionsFromAPI();
        if (!loaded) {
            alert('❌ Không thể tải câu hỏi. Vui lòng thử lại!');
            return;
        }
    }

    // Initialize questions grid
    initQuestionsGrid();

    // Load first question
    loadQuestion();

    // Start timer
    startTimer();

    // Update stats
    updateStats();
}

// Initialize Questions Grid in Sidebar
function initQuestionsGrid() {
    const grid = document.getElementById('questionsGrid');
    grid.innerHTML = '';

    for (let i = 0; i < mbtiQuestions.length; i++) {
        const dot = document.createElement('div');
        dot.className = 'question-dot';
        dot.textContent = i + 1;
        dot.onclick = () => goToQuestion(i);
        grid.appendChild(dot);
    }

    updateQuestionsGrid();
}

// Update Questions Grid
function updateQuestionsGrid() {
    const dots = document.querySelectorAll('.question-dot');

    dots.forEach((dot, index) => {
        dot.classList.remove('current', 'answered');

        if (index === currentQuestion) {
            dot.classList.add('current');
        } else if (answers[index] !== undefined) {
            dot.classList.add('answered');
        }
    });
}

// Go to specific question
function goToQuestion(index) {
    currentQuestion = index;
    loadQuestion();
    updateQuestionsGrid();
    updateStats();
}

// Load Question
function loadQuestion() {
    const question = mbtiQuestions[currentQuestion];
    document.getElementById('questionNumber').textContent = `Câu hỏi ${currentQuestion + 1}`;
    document.getElementById('questionText').textContent = question.text;

    const answersContainer = document.getElementById('answersContainer');
    answersContainer.innerHTML = '';

    question.answers.forEach((answer, index) => {
        const answerDiv = document.createElement('div');
        answerDiv.className = 'answer-option';
        if (answers[currentQuestion] === index) {
            answerDiv.classList.add('selected');
        }

        answerDiv.innerHTML = `
            <div class="answer-radio"></div>
            <span>${answer}</span>
        `;

        answerDiv.onclick = () => selectAnswer(index);
        answersContainer.appendChild(answerDiv);
    });

    // Update progress
    const progress = ((currentQuestion + 1) / mbtiQuestions.length) * 100;
    document.getElementById('progressFill').style.width = `${progress}%`;
    document.getElementById('progressText').textContent = `Câu ${currentQuestion + 1} / ${mbtiQuestions.length}`;

    // Update buttons
    document.getElementById('btnPrev').disabled = currentQuestion === 0;
    document.getElementById('btnNext').disabled = false;
}

// Select Answer
function selectAnswer(answerIndex) {
    answers[currentQuestion] = answerIndex;
    
    // Update UI
    const answerOptions = document.querySelectorAll('.answer-option');
    answerOptions.forEach((option, index) => {
        option.classList.toggle('selected', index === answerIndex);
    });

    updateQuestionsGrid();
    updateStats();
}

// Navigation
function nextQuestion() {
    if (currentQuestion < mbtiQuestions.length - 1) {
        currentQuestion++;
    } else {
        currentQuestion = 0;
    }
    
    loadQuestion();
    updateQuestionsGrid();
    updateStats();
}

function previousQuestion() {
    if (currentQuestion > 0) {
        currentQuestion--;
        loadQuestion();
        updateQuestionsGrid();
        updateStats();
    }
}

// Update Stats
function updateStats() {
    const answeredCount = Object.keys(answers).length;
    const remainingCount = mbtiQuestions.length - answeredCount;

    document.getElementById('answeredCount').textContent = answeredCount;
    document.getElementById('remainingCount').textContent = remainingCount;
}

// Timer Functions
function startTimer() {
    startTime = new Date();

    timerInterval = setInterval(() => {
        const now = new Date();
        const diff = Math.floor((now - startTime) / 1000);
        const minutes = Math.floor(diff / 60);
        const seconds = diff % 60;

        document.getElementById('timerValue').textContent =
            `${String(minutes).padStart(2, '0')}:${String(seconds).padStart(2, '0')}`;
    }, 1000);
}

function stopTimer() {
    if (timerInterval) {
        clearInterval(timerInterval);
    }
}

function getTimeSpent() {
    if (!startTime) return 0;
    const now = new Date();
    return Math.floor((now - startTime) / 1000);
}

// ✅ Submit Test - Call API
async function submitTest() {
    // Check if all questions are answered
    const unanswered = mbtiQuestions.length - Object.keys(answers).length;
    
    if (unanswered > 0) {
        const confirmSubmit = confirm(
            `⚠️ Bạn còn ${unanswered} câu chưa trả lời.\n\n` +
            `Kết quả có thể không chính xác nếu bạn chưa trả lời đủ câu hỏi.\n\n` +
            `Bạn có chắc muốn xem kết quả ngay?`
        );
        
        if (!confirmSubmit) {
            return;
        }
    }

    stopTimer();

    // ✅ Prepare submission data
    const submissionData = {
        userId: null, // TODO: Get from logged in user
        answers: {},
        timeSpent: getTimeSpent()
    };

    // Convert answers to API format: QuestionId => OptionId
    Object.keys(answers).forEach(questionIndex => {
        const question = mbtiQuestions[questionIndex];
        const answerIndex = answers[questionIndex];
        const option = question.options[answerIndex];
        
        submissionData.answers[question.id] = option.optionId;
    });

    try {
        // Show loading
        const btnSubmit = document.getElementById('btnSubmit');
        const originalText = btnSubmit.innerHTML;
        btnSubmit.innerHTML = '<i class="bi bi-hourglass-split"></i> Đang xử lý...';
        btnSubmit.disabled = true;

        // ✅ Call API
        const response = await fetch('/MBTITest/SubmitTest', {
            method: 'POST',
            headers: {
                'Content-Type': 'application/json',
            },
            body: JSON.stringify(submissionData)
        });

        const result = await response.json();

        // Restore button
        btnSubmit.innerHTML = originalText;
        btnSubmit.disabled = false;

        if (result.success && result.result) {
            displayResult(result.result);
            sessionId = result.sessionId;
        } else {
            alert('❌ ' + (result.message || 'Có lỗi xảy ra khi xử lý kết quả'));
        }
    } catch (error) {
        console.error('Error submitting test:', error);
        alert('❌ Không thể gửi kết quả. Vui lòng thử lại!');
        
        // Restore button
        const btnSubmit = document.getElementById('btnSubmit');
        btnSubmit.innerHTML = '<i class="bi bi-check-circle"></i> Xem kết quả';
        btnSubmit.disabled = false;
    }
}

// ✅ Display Result
function displayResult(result) {
    // Display result
    document.getElementById('resultType').textContent = result.typeName || result.typeCode;
    document.getElementById('resultDescription').textContent = result.description;

    // Fill strengths
    const strengthsList = document.getElementById('strengths');
    strengthsList.innerHTML = '';
    result.strengths.forEach(strength => {
        const li = document.createElement('li');
        li.textContent = strength;
        strengthsList.appendChild(li);
    });

    // Fill weaknesses
    const weaknessesList = document.getElementById('weaknesses');
    weaknessesList.innerHTML = '';
    result.weaknesses.forEach(weakness => {
        const li = document.createElement('li');
        li.textContent = weakness;
        weaknessesList.appendChild(li);
    });

    // Fill careers
    const careersList = document.getElementById('careers');
    careersList.innerHTML = '';
    result.careers.forEach(career => {
        const li = document.createElement('li');
        li.textContent = career;
        careersList.appendChild(li);
    });

    // Fill work style
    const workStyleList = document.getElementById('workStyle');
    workStyleList.innerHTML = '';
    (result.workStyle || []).forEach(style => {
        const li = document.createElement('li');
        li.textContent = style;
        workStyleList.appendChild(li);
    });

    // Show result section
    document.getElementById('resultSection').style.display = 'block';
    document.getElementById('resultSection').scrollIntoView({ behavior: 'smooth' });
}

// Helper Functions
function downloadResult() {
    alert('Tính năng tải xuống kết quả đang được phát triển!');
}

function retakeTest() {
    if (confirm('Bạn có chắc muốn làm lại bài test?')) {
        initTest();
    }
}

function shareResult() {
    alert('Tính năng chia sẻ kết quả đang được phát triển!');
}

// ✅ Initialize on page load
document.addEventListener('DOMContentLoaded', async () => {
    console.log('🚀 MBTI Test - Loading from database...');
    await initTest();
});