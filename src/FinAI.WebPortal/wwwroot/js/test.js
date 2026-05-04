// ===== TEST PAGE JAVASCRIPT =====
let questions = [];
let currentQuestion = 0;
let answers = {};
let startTime = null;
let timerInterval = null;
let testId = null;

// ===== LOCAL STORAGE KEYS =====
const STORAGE_PREFIX = 'test_session_';
const getStorageKey = (testId) => `${STORAGE_PREFIX}${testId}`;

// ===== LOCAL STORAGE FUNCTIONS =====
function saveProgress() {
    if (!testId) return;
    
    const sessionData = {
        testId: testId,
        currentQuestion: currentQuestion,
        answers: answers,
        startTime: startTime ? startTime.getTime() : null,
        lastSaved: new Date().getTime()
    };
    
    try {
        localStorage.setItem(getStorageKey(testId), JSON.stringify(sessionData));
        console.log('💾 Progress saved to localStorage');
    } catch (error) {
        console.error('Failed to save progress:', error);
    }
}

function loadProgress() {
    if (!testId) return null;
    
    try {
        const savedData = localStorage.getItem(getStorageKey(testId));
        if (savedData) {
            const sessionData = JSON.parse(savedData);
            console.log('📂 Progress loaded from localStorage:', sessionData);
            return sessionData;
        }
    } catch (error) {
        console.error('Failed to load progress:', error);
    }
    
    return null;
}

function clearProgress() {
    if (!testId) return;
    
    try {
        localStorage.removeItem(getStorageKey(testId));
        console.log('🗑️ Progress cleared from localStorage');
    } catch (error) {
        console.error('Failed to clear progress:', error);
    }
}

function showRestorePrompt(savedData) {
    const answeredCount = Object.keys(savedData.answers).length;
    const lastSaved = new Date(savedData.lastSaved);
    const timeAgo = getTimeAgo(lastSaved);
    
    return confirm(
        `📝 Bạn có một phiên làm bài chưa hoàn thành!\n\n` +
        `• Đã trả lời: ${answeredCount}/${questions.length} câu\n` +
        `• Lưu lần cuối: ${timeAgo}\n\n` +
        `Bạn có muốn tiếp tục làm bài?`
    );
}

function getTimeAgo(date) {
    const seconds = Math.floor((new Date() - date) / 1000);
    
    if (seconds < 60) return 'vừa xong';
    if (seconds < 3600) return `${Math.floor(seconds / 60)} phút trước`;
    if (seconds < 86400) return `${Math.floor(seconds / 3600)} giờ trước`;
    return `${Math.floor(seconds / 86400)} ngày trước`;
}

// ===== HELPER FUNCTIONS =====
function showError(message) {
    const container = document.querySelector('.test-container');
    if (container) {
        container.innerHTML = `
            <div style="text-align: center; padding: 3rem; color: #ef4444;">
                <i class="bi bi-exclamation-triangle" style="font-size: 3rem; margin-bottom: 1rem;"></i>
                <h3>${message}</h3>
                <button onclick="window.location.reload()" 
                        style="margin-top: 1rem; padding: 0.5rem 1rem; 
                               background: #3b82f6; color: white; border: none; 
                               border-radius: 0.5rem; cursor: pointer;">
                    Thử lại
                </button>
            </div>
        `;
    }
}

function getTestIdFromUrl() {
    const urlParams = new URLSearchParams(window.location.search);
    const id = urlParams.get('testId');

    console.log('URL:', window.location.href);
    console.log('TestId from URL:', id);

    if (!id || id.trim() === '') {
        console.error('Invalid testId:', id);
        return null;
    }

    return id;
}

async function loadQuestionsFromAPI(testIdParam) {
    if (!testIdParam) {
        console.error('Invalid testId provided:', testIdParam);
        showError('TestId không hợp lệ');
        return false;
    }

    try {
        console.log(`Loading questions for testId: ${testIdParam}`);

        const response = await fetch(`/Test/GetQuestions?testId=${testIdParam}`);

        if (!response.ok) {
            throw new Error(`HTTP ${response.status}: ${response.statusText}`);
        }

        const result = await response.json();
        console.log('API Response:', result);

        if (result.success && result.data && result.data.length > 0) {
            questions = result.data.map(q => ({
                id: q.questionId,
                text: q.questionText,
                dimension: q.scoreDimension,
                category: q.questionCategory,
                answers: q.options.map(opt => opt.optionText),
                options: q.options,
                type: q.questionType,
                displayOrder: q.displayOrder
            }));

            console.log(`✅ Loaded ${questions.length} questions into array`);
            return true;
        } else {
            console.warn('No questions found:', result.message);
            showError(result.message || 'Không tìm thấy câu hỏi');
            return false;
        }
    } catch (error) {
        console.error('❌ Failed to load questions:', error);
        showError('Không thể tải câu hỏi. Vui lòng thử lại!');
        return false;
    }
}

// ===== TEST INITIALIZATION =====
async function initTest() {
    console.log('🚀 Initializing test...');

    currentQuestion = 0;
    answers = {};

    if (questions.length === 0) {
        testId = getTestIdFromUrl();
        if (!testId) {
            showError('Không tìm thấy Test ID trong URL');
            return;
        }

        const loaded = await loadQuestionsFromAPI(testId);
        if (!loaded) {
            console.error('❌ Failed to load questions');
            return;
        }
    }

    console.log(`✅ Test initialized with ${questions.length} questions`);

    // Check for saved progress
    const savedProgress = loadProgress();
    if (savedProgress && savedProgress.answers && Object.keys(savedProgress.answers).length > 0) {
        if (showRestorePrompt(savedProgress)) {
            // Restore progress
            currentQuestion = savedProgress.currentQuestion || 0;
            answers = savedProgress.answers || {};
            
            // Restore timer
            if (savedProgress.startTime) {
                startTime = new Date(savedProgress.startTime);
            }
            
            console.log('✅ Progress restored');
        } else {
            // Start fresh
            clearProgress();
        }
    }

    initQuestionsGrid();
    loadQuestion();
    startTimer();
    updateStats();
    
    // Auto-save every 5 seconds
    setInterval(() => {
        saveProgress();
    }, 5000);
}

// ===== QUESTION NAVIGATION =====
function initQuestionsGrid() {
    const grid = document.getElementById('questionsGrid');
    if (!grid) return;

    grid.innerHTML = '';

    for (let i = 0; i < questions.length; i++) {
        const dot = document.createElement('div');
        dot.className = 'question-dot';
        dot.textContent = i + 1;
        dot.onclick = () => goToQuestion(i);
        grid.appendChild(dot);
    }

    updateQuestionsGrid();
}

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

function goToQuestion(index) {
    if (index < 0 || index >= questions.length) {
        console.warn('Invalid question index:', index);
        return;
    }

    currentQuestion = index;
    loadQuestion();
    updateQuestionsGrid();
    updateStats();
}

function loadQuestion() {
    if (questions.length === 0) {
        console.error('No questions loaded');
        return;
    }

    const question = questions[currentQuestion];

    const questionNumberEl = document.getElementById('questionNumber');
    const questionTextEl = document.getElementById('questionText');

    if (questionNumberEl) {
        questionNumberEl.textContent = `Câu hỏi ${currentQuestion + 1}`;
    }

    if (questionTextEl) {
        questionTextEl.textContent = question.text;
    }

    const answersContainer = document.getElementById('answersContainer');
    if (!answersContainer) {
        console.error('Answers container not found');
        return;
    }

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

    const progress = ((currentQuestion + 1) / questions.length) * 100;
    const progressFill = document.getElementById('progressFill');
    const progressText = document.getElementById('progressText');

    if (progressFill) {
        progressFill.style.width = `${progress}%`;
    }

    if (progressText) {
        progressText.textContent = `Câu ${currentQuestion + 1} / ${questions.length}`;
    }

    const btnPrev = document.getElementById('btnPrev');
    const btnNext = document.getElementById('btnNext');

    if (btnPrev) {
        btnPrev.disabled = currentQuestion === 0;
    }

    if (btnNext) {
        btnNext.disabled = false;
    }
}

function selectAnswer(answerIndex) {
    answers[currentQuestion] = answerIndex;

    const answerOptions = document.querySelectorAll('.answer-option');
    answerOptions.forEach((option, index) => {
        option.classList.toggle('selected', index === answerIndex);
    });

    updateQuestionsGrid();
    updateStats();
    
    // Save progress immediately when answer is selected
    saveProgress();
}

function nextQuestion() {
    if (currentQuestion < questions.length - 1) {
        currentQuestion++;
        loadQuestion();
        updateQuestionsGrid();
        updateStats();
    }
}

function previousQuestion() {
    if (currentQuestion > 0) {
        currentQuestion--;
        loadQuestion();
        updateQuestionsGrid();
        updateStats();
    }
}

function updateStats() {
    const answeredCount = Object.keys(answers).length;
    const remainingCount = questions.length - answeredCount;

    const answeredEl = document.getElementById('answeredCount');
    const remainingEl = document.getElementById('remainingCount');

    if (answeredEl) answeredEl.textContent = answeredCount;
    if (remainingEl) remainingEl.textContent = remainingCount;
    
    // Update submit button state
    const btnSubmit = document.getElementById('btnSubmit');
    if (btnSubmit) {
        if (answeredCount === questions.length) {
            btnSubmit.classList.add('ready');
            btnSubmit.innerHTML = '<i class="bi bi-check-circle-fill"></i> Xem kết quả';
        } else {
            btnSubmit.classList.remove('ready');
            btnSubmit.innerHTML = `<i class="bi bi-lock-fill"></i> Trả lời hết ${remainingCount} câu còn lại`;
        }
    }
}

// ===== TIMER FUNCTIONS =====
function startTimer() {
    startTime = new Date();

    timerInterval = setInterval(() => {
        const now = new Date();
        const diff = Math.floor((now - startTime) / 1000);
        const minutes = Math.floor(diff / 60);
        const seconds = diff % 60;

        const timerEl = document.getElementById('timerValue');
        if (timerEl) {
            timerEl.textContent =
                `${String(minutes).padStart(2, '0')}:${String(seconds).padStart(2, '0')}`;
        }
    }, 1000);
}

function stopTimer() {
    if (timerInterval) {
        clearInterval(timerInterval);
        timerInterval = null;
    }
}

function getTimeSpent() {
    if (!startTime) return 0;
    const now = new Date();
    return Math.floor((now - startTime) / 1000);
}

// ===== TEST SUBMISSION =====
async function submitTest() {
    if (questions.length === 0) {
        alert('❌ Không có câu hỏi để submit!');
        return;
    }

    const unanswered = questions.length - Object.keys(answers).length;

    // ✅ VALIDATION: Bắt buộc trả lời hết câu hỏi
    if (unanswered > 0) {
        // Tìm câu hỏi đầu tiên chưa trả lời
        let firstUnanswered = -1;
        for (let i = 0; i < questions.length; i++) {
            if (answers[i] === undefined) {
                firstUnanswered = i;
                break;
            }
        }
        
        alert(
            `⚠️ Bạn phải trả lời hết ${questions.length} câu hỏi!\n\n` +
            `Còn ${unanswered} câu chưa trả lời.\n\n` +
            `Vui lòng hoàn thành tất cả câu hỏi trước khi xem kết quả.`
        );
        
        // Chuyển đến câu hỏi đầu tiên chưa trả lời
        if (firstUnanswered !== -1) {
            goToQuestion(firstUnanswered);
        }
        
        return;
    }

    // Confirm submit
    const confirmSubmit = confirm(
        `✅ Bạn đã trả lời đủ ${questions.length} câu hỏi!\n\n` +
        `Bạn có chắc muốn xem kết quả?`
    );

    if (!confirmSubmit) return;

    stopTimer();

    const realUserId = window.currentUserId ? window.currentUserId : null;

    console.log("👤 Logged in User ID:", realUserId);

    const submissionData = {
        testId: testId || getTestIdFromUrl(),
        userId: realUserId,
        answers: {},
        timeSpent: getTimeSpent()
    };

    Object.keys(answers).forEach(questionIndex => {
        const question = questions[questionIndex];
        const answerIndex = answers[questionIndex];
        const option = question.options[answerIndex];
        submissionData.answers[question.id] = option.optionId;
    });

    console.log('📤 Submitting test:', submissionData);

    try {
        const btnSubmit = document.getElementById('btnSubmit');
        if (btnSubmit) {
            const originalText = btnSubmit.innerHTML;
            btnSubmit.innerHTML = '<i class="bi bi-hourglass-split"></i> Đang xử lý...';
            btnSubmit.disabled = true;

            const response = await fetch('/Test/SubmitTest', {
                method: 'POST',
                headers: { 'Content-Type': 'application/json' },
                body: JSON.stringify(submissionData)
            });

            const result = await response.json();
            console.log('📥 Server response:', result);

            btnSubmit.innerHTML = originalText;
            btnSubmit.disabled = false;

            if (result.success && result.data) {
                // Clear saved progress after successful submission
                clearProgress();
                
                const sessionId = result.data.sessionId;
                window.location.href = `/Result/Index?sessionId=${sessionId}`;
            } else {
                alert('❌ ' + (result.message || 'Có lỗi xảy ra khi xử lý kết quả'));
            }
        }
    } catch (error) {
        console.error('❌ Error submitting test:', error);
        alert('❌ Không thể gửi kết quả! Vui lòng thử lại.');

        const btnSubmit = document.getElementById('btnSubmit');
        if (btnSubmit) {
            btnSubmit.innerHTML = '<i class="bi bi-check-circle"></i> Xem kết quả';
            btnSubmit.disabled = false;
        }
    }
}

// ===== INITIALIZE ON PAGE LOAD =====
document.addEventListener('DOMContentLoaded', async () => {
    console.log('🚀 Test Page Loaded');
    await initTest();
});

// ===== PREVENT ACCIDENTAL PAGE LEAVE =====
window.addEventListener('beforeunload', (e) => {
    // Only warn if test is in progress and not all questions answered
    if (questions.length > 0 && Object.keys(answers).length < questions.length) {
        e.preventDefault();
        e.returnValue = ''; // Chrome requires returnValue to be set
        return 'Bạn có chắc muốn rời khỏi? Tiến trình làm bài của bạn đã được lưu.';
    }
});