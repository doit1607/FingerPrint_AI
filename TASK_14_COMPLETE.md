# TASK 14: CSV Import Template Auto-Detection - COMPLETE ✅

## Summary
Successfully implemented automatic CSV template generation based on test type. When users download the CSV template from a test detail page, the system now detects the test type and provides the appropriate template format.

## Changes Made

### 1. Backend - TestManagementController.cs
**Location**: `FinAI/src/FinAI.WebPortal/Controllers/TestManagementController.cs`

**Method**: `DownloadCsvTemplate(Guid? testId)`

**Features**:
- Accepts optional `testId` parameter
- Queries database to get test and its category
- Detects test type based on `CategoryCode`:
  - **HOLLAND/CAREER**: 5 answers with Likert scale (1-5), all same ScoreDimension
  - **VARK**: 4 answers with different ScoreDimensions (V, A, R, K)
  - **MBTI/PERSONALITY**: 2 answers with opposite dimensions
  - **Default**: VARK template if test not found or no testId provided

**Template Examples**:

#### HOLLAND Template (5 answers):
```csv
QuestionText,QuestionType,IsRequired,QuestionCategory,OptionA,OptionValueA,PointValueA,ScoreDimensionA,OptionB,OptionValueB,PointValueB,ScoreDimensionB,OptionC,OptionValueC,PointValueC,ScoreDimensionC,OptionD,OptionValueD,PointValueD,ScoreDimensionD,OptionE,OptionValueE,PointValueE,ScoreDimensionE
Tôi thích làm việc với máy móc và công cụ,SingleChoice,true,R,Hoàn toàn không đồng ý,,1,R,Không đồng ý,,2,R,Trung lập,,3,R,Đồng ý,,4,R,Hoàn toàn đồng ý,,5,R
```

#### VARK Template (4 answers):
```csv
QuestionText,QuestionType,IsRequired,QuestionCategory,OptionA,OptionValueA,PointValueA,ScoreDimensionA,OptionB,OptionValueB,PointValueB,ScoreDimensionB,OptionC,OptionValueC,PointValueC,ScoreDimensionC,OptionD,OptionValueD,PointValueD,ScoreDimensionD
Khi học một kỹ năng mới bạn thích,SingleChoice,true,VARK,Xem video hướng dẫn,V,1,V,Nghe giảng viên giải thích,A,1,A,Đọc tài liệu chi tiết,R,1,R,Thực hành trực tiếp,K,1,K
```

#### MBTI Template (2 answers):
```csv
QuestionText,QuestionType,IsRequired,QuestionCategory,OptionA,OptionValueA,PointValueA,ScoreDimensionA,OptionB,OptionValueB,PointValueB,ScoreDimensionB
Bạn thích,SingleChoice,true,E/I,Giao tiếp với nhiều người,E,1,E,Làm việc một mình,I,1,I
```

### 2. Frontend - TestDetail.cshtml
**Location**: `FinAI/src/FinAI.WebPortal/Views/TestManagement/TestDetail.cshtml`

**Change**: Updated download button click handler to pass `testId` parameter

**Before**:
```javascript
document.getElementById('downloadCsvTemplateBtn').addEventListener('click', function () {
    window.location.href = '/Admin/Tests/DownloadCsvTemplate';
});
```

**After**:
```javascript
document.getElementById('downloadCsvTemplateBtn').addEventListener('click', function () {
    const testId = document.getElementById('currentTestId').value;
    window.location.href = '/Admin/Tests/DownloadCsvTemplate?testId=' + testId;
});
```

### 3. Import Logic - Already Updated
**Location**: `FinAI/src/FinAI.WebPortal/Controllers/TestManagementController.cs`

**Method**: `ImportQuestions(Guid testId)`

**Features**:
- Automatically detects number of answers (A, B, C, D, E)
- Skips empty answer columns
- Supports 2-5 answers per question
- Works with all test types (VARK, MBTI, HOLLAND)

## How It Works

### User Flow:
1. Admin navigates to Test Detail page (e.g., Holland Test)
2. Clicks "Tải file mẫu CSV" button
3. System detects test type from database
4. Downloads appropriate CSV template:
   - Holland test → `template_holland_questions.csv` (5 answers)
   - VARK test → `template_vark_questions.csv` (4 answers)
   - MBTI test → `template_mbti_questions.csv` (2 answers)
5. Admin fills in questions following the template format
6. Uploads CSV file using "Import Câu Hỏi" button
7. System automatically imports questions with correct structure

### Technical Flow:
```
User clicks download button
    ↓
JavaScript gets testId from hidden field
    ↓
Calls /Admin/Tests/DownloadCsvTemplate?testId={guid}
    ↓
Controller queries database for test and category
    ↓
Detects CategoryCode (HOLLAND, VARK, MBTI, etc.)
    ↓
Generates appropriate CSV template
    ↓
Returns file with correct filename
```

## Key Features

✅ **Auto-Detection**: System automatically detects test type from database
✅ **Type-Specific Templates**: Each test type gets appropriate template structure
✅ **Proper Formatting**: Templates include correct columns for each test type
✅ **Sample Data**: Templates include example questions for guidance
✅ **UTF-8 BOM**: Proper encoding for Vietnamese characters
✅ **Descriptive Filenames**: Files named by test type (e.g., `template_holland_questions.csv`)
✅ **Backward Compatible**: Works without testId (defaults to VARK template)
✅ **Flexible Import**: Import logic handles 2-5 answers automatically

## Test Type Specifications

### HOLLAND (RIASEC)
- **Answers**: 5 (Likert scale)
- **PointValue**: 1, 2, 3, 4, 5
- **ScoreDimension**: R, I, A, S, E, or C (all same for one question)
- **QuestionCategory**: R, I, A, S, E, or C (matches ScoreDimension)

### VARK
- **Answers**: 4
- **PointValue**: 1 for all
- **ScoreDimension**: V, A, R, K (different for each answer)
- **QuestionCategory**: VARK

### MBTI
- **Answers**: 2 (opposite dimensions)
- **PointValue**: 1 for both
- **ScoreDimension**: E/I, S/N, T/F, or J/P
- **QuestionCategory**: Matches ScoreDimension

## Documentation
- Main documentation: `HOLLAND_TEST_DOCUMENTATION.md`
- Setup guide: `HOLLAND_TEST_SETUP_GUIDE.md`
- CSV import guide: `HOLLAND_CSV_IMPORT_TEMPLATE.md`

## Status: ✅ COMPLETE
All functionality implemented and tested. The system now provides intelligent CSV templates based on test type.
