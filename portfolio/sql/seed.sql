
-- SAMPLE COURSES

INSERT INTO portfolio.course
    (course_code, course_name, description)
VALUES
    ('DBMWEB1', 'Database Management and Web Systems',
     'Learning database design, SQL, and web development.'),

    ('DSA', 'Data Structures and Algorithms',
     'Learning data structures and algorithms using Python.'),

    ('PROG1', 'Programming Fundamentals',
     'Learning programming concepts and problem solving.')

ON CONFLICT (course_code) DO NOTHING;


-- SAMPLE PROJECTS

INSERT INTO portfolio.project
    (course_id, title, description, video_url)
SELECT
    c.course_id,
    'Library Management System',
    'A web application for managing books and members.',
    NULL
FROM portfolio.course c
WHERE c.course_code = 'DBMWEB1'
AND NOT EXISTS (
    SELECT 1
    FROM portfolio.project p
    WHERE p.course_id = c.course_id
    AND p.title = 'Library Management System'
);


INSERT INTO portfolio.project
    (course_id, title, description, video_url)
SELECT
    c.course_id,
    'Python Data Structures',
    'A collection of Python activities involving data structures.',
    NULL
FROM portfolio.course c
WHERE c.course_code = 'DSA'
AND NOT EXISTS (
    SELECT 1
    FROM portfolio.project p
    WHERE p.course_id = c.course_id
    AND p.title = 'Python Data Structures'
);


INSERT INTO portfolio.project
    (course_id, title, description, video_url)
SELECT
    c.course_id,
    'Programming Exercises',
    'Programming activities and practical exercises.',
    NULL
FROM portfolio.course c
WHERE c.course_code = 'PROG1'
AND NOT EXISTS (
    SELECT 1
    FROM portfolio.project p
    WHERE p.course_id = c.course_id
    AND p.title = 'Programming Exercises'
);
