
CREATE SCHEMA IF NOT EXISTS portfolio;

CREATE TABLE IF NOT EXISTS portfolio.course
(
    course_id BIGINT GENERATED ALWAYS AS IDENTITY,
    course_code VARCHAR(20) NOT NULL,
    course_name VARCHAR(100) NOT NULL,
    description TEXT,

    CONSTRAINT pk_course PRIMARY KEY (course_id),
    CONSTRAINT uq_course_code UNIQUE (course_code),
    CONSTRAINT ck_course_code
        CHECK (course_code ~ '^[A-Z0-9_-]{2,20}$'),
    CONSTRAINT ck_course_name
        CHECK (LENGTH(TRIM(course_name)) > 0)
);

CREATE TABLE IF NOT EXISTS portfolio.project
(
    project_id BIGINT GENERATED ALWAYS AS IDENTITY,
    course_id BIGINT NOT NULL,
    title VARCHAR(150) NOT NULL,
    description TEXT,
    video_url TEXT,

    CONSTRAINT pk_project PRIMARY KEY (project_id),
    CONSTRAINT fk_project_course
        FOREIGN KEY (course_id)
        REFERENCES portfolio.course(course_id)
        ON DELETE CASCADE,
    CONSTRAINT ck_project_title
        CHECK (LENGTH(TRIM(title)) > 0),
    CONSTRAINT ck_project_video
        CHECK (
            video_url IS NULL OR
            video_url ~* '^https?://(www\.)?(youtube\.com/watch\?v=|youtu\.be/|youtube\.com/shorts/)'
        )
);

CREATE TABLE IF NOT EXISTS portfolio.project_image
(
    image_id BIGINT GENERATED ALWAYS AS IDENTITY,
    project_id BIGINT NOT NULL,
    image_url TEXT NOT NULL,

    CONSTRAINT pk_project_image PRIMARY KEY (image_id),
    CONSTRAINT fk_project_image_project
        FOREIGN KEY (project_id)
        REFERENCES portfolio.project(project_id)
        ON DELETE CASCADE,
    CONSTRAINT uq_project_image_url
        UNIQUE (project_id, image_url),
    CONSTRAINT ck_project_image_url
        CHECK (image_url ~* '^https?://[^[:space:]]+$')
);
