CREATE TABLE chat_messages (
    id UUID PRIMARY KEY DEFAULT gen_random_uuid(),
    room_id UUID REFERENCES rooms(id) ON DELETE CASCADE,
    session_id UUID REFERENCES game_sessions(id) ON DELETE CASCADE,
    user_id UUID NOT NULL REFERENCES users(id) ON DELETE CASCADE,
    content TEXT NOT NULL,
    message_type VARCHAR(20) DEFAULT 'text' CHECK (message_type IN ('text', 'emote', 'system')),
    created_at TIMESTAMPTZ DEFAULT now(),
    CHECK (room_id IS NOT NULL OR session_id IS NOT NULL)
);

CREATE INDEX idx_chat_messages_room ON chat_messages (room_id, created_at DESC) WHERE room_id IS NOT NULL;
CREATE INDEX idx_chat_messages_session ON chat_messages (session_id, created_at DESC) WHERE session_id IS NOT NULL;
