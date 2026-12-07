# תרשימי ארכיטקטורה ופרומפטים לתיק הפרויקט (883589)

קובץ זה נוצר אוטומטית מתוך קוד הפרויקט על ידי `Generate-Architecture-Diagrams.py`.
הוא מכיל את **תרשים זרימת המסכים (Screen Flow Diagram)** ואת **תרשים המחלקות (UML Class Diagram)** — כולל **תמונות PNG ויזואליות מוכנות** (`Learning/Images/Screen-Flow.png` ו-`Learning/Images/Architecture-UML.png`) — לשילוב בפרק **"מבנה / ארכיטקטורה של הפרויקט"** בתיק הפרויקט ובספר הלמידה (`MAUI-Learning-Book.pdf`).

---

## 1. תרשים זרימת מסכים (Screen Flow Diagram)

![תרשים זרימת מסכים (Screen Flow)](../Images/Screen-Flow.png)

```mermaid
flowchart TD
  AppShell(["AppShell (נקודת פתיחה וניווט)"])
  AppShell -->|"Shell Tab / Flyout"| MainPage
```

### פרומפט שמור ליצירת תרשים זרימת המסכים בעיצוב גרפי:
> צור תרשים זרימת מסכים (Screen Flow Diagram) נקי וברור עבור אפליקציית .NET MAUI. מסך הפתיחה וההיררכיה הראשיים מנוהלים ב-`AppShell`, והמסכים בפרויקט הם: `MainPage`. הצג חיצים ברורים למעברי הניווט (`Shell.Current.GoToAsync`) בין המסכים לפי מבנה ה-Mermaid שלעיל.

---

## 2. תרשים מחלקות (UML Class Diagram)

![תרשים מחלקות (UML Class Diagram)](../Images/Architecture-UML.png)

```mermaid
classDiagram
  direction TB
  class AppShell {
  }
  class MainPage {
  }
  class FakeAiChatService {
    +string Reply
    +Exception? ExceptionToThrow
    +List~List~ChatMessage~~ Calls
    +string? LastSystemInstruction
    +SendAsync() Task~string~
  }
  class FakeAiJsonService {
    +string Json
    +string? LastPrompt
    +JsonNode? LastSchema
    +GetJsonAsync() Task~string~
  }
  class FakeAiStreamingService {
    +List~string~ Chunks
    +int? PauseAfter
    +Exception? ExceptionToThrow
    +StreamAsync() IAsyncEnumerable~string~
  }
  class FakeAiTextService {
    +string Reply
    +Exception? ExceptionToThrow
    +List~string~ Prompts
    +Action? DuringCall
    +AskAsync() Task~string~
  }
  class FakeApiKeyService {
    +string? Key
    +int SaveCalls
    +bool ThrowOnSave
    +GetAsync() Task~string?~
    +SaveAsync() Task
    +Clear() void
    +HasKeyAsync() Task~bool~
  }
  class FakeChatClient {
    +string Reply
    +List~ChatMessage~ LastMessages
    +ChatOptions? LastOptions
    +FakeChatClient Client
    +GetResponseAsync() Task~ChatResponse~
    +GetStreamingResponseAsync() IAsyncEnumerable~ChatResponseUpdate~
    +GetService() object?
    +Dispose() void
    +GetChatClientAsync() Task~IChatClient~
  }
  class FakeChatClientFactory {
    +string Reply
    +List~ChatMessage~ LastMessages
    +ChatOptions? LastOptions
    +FakeChatClient Client
    +GetResponseAsync() Task~ChatResponse~
    +GetStreamingResponseAsync() IAsyncEnumerable~ChatResponseUpdate~
    +GetService() object?
    +Dispose() void
    +GetChatClientAsync() Task~IChatClient~
  }
  class InMemorySecureStorage {
    +GetAsync() Task~string?~
    +SetAsync() Task
    +Remove() bool
    +RemoveAll() void
  }
  class SmokeTests {
    +App_assembly_can_be_loaded_by_the_test_project() void
  }
  class ConfigurationTests {
    +Default_settings_are_valid() void
    +Temperature_out_of_range_is_invalid() void
    +Empty_model_is_invalid() void
    +ConfigFactory_copies_settings_into_sdk_config() void
    +ConfigFactory_can_override_system_instruction() void
    +AddAiServices_registers_settings_as_singleton() void
    +AddAiServices_rejects_invalid_settings() void
    +Default_settings_are_valid() void
  }
  class ConfigurationTests {
    +Default_settings_are_valid() void
    +Temperature_out_of_range_is_invalid() void
    +Empty_model_is_invalid() void
    +ConfigFactory_copies_settings_into_sdk_config() void
    +ConfigFactory_can_override_system_instruction() void
    +AddAiServices_registers_settings_as_singleton() void
    +AddAiServices_rejects_invalid_settings() void
    +Default_settings_are_valid() void
  }
  class ApiKeyTaskTests {
    +KeyMasker_shows_only_first_and_last_four_characters() void
    +KeyMasker_hides_short_keys_completely() void
    +KeyMasker_reports_missing_key() void
    +LoadAsync_shows_masked_key() Task
    +ClearKeyAsync_removes_key_and_updates_screen() Task
    +ClearKeyCommand_exists() void
    +KeyMasker_shows_only_first_and_last_four_characters() void
    +KeyMasker_hides_short_keys_completely() void
  }
  class ApiKeyTaskTests {
    +KeyMasker_shows_only_first_and_last_four_characters() void
    +KeyMasker_hides_short_keys_completely() void
    +KeyMasker_reports_missing_key() void
    +LoadAsync_shows_masked_key() Task
    +ClearKeyAsync_removes_key_and_updates_screen() Task
    +ClearKeyCommand_exists() void
    +KeyMasker_shows_only_first_and_last_four_characters() void
    +KeyMasker_hides_short_keys_completely() void
  }
  class ApiKeyTests {
    +SaveAsync_stores_trimmed_key_in_secure_storage() Task
    +SaveAsync_rejects_empty_key() Task
    +GetAsync_prefers_secure_storage_over_environment() Task
    +GetAsync_falls_back_to_environment_variable() Task
    +Clear_removes_key() Task
    +SettingsViewModel_saves_key_and_clears_the_entry() Task
    +SettingsViewModel_cannot_save_empty_key() void
    +SettingsViewModel_shows_error_when_saving_fails() Task
  }
  class ApiKeyTests {
    +SaveAsync_stores_trimmed_key_in_secure_storage() Task
    +SaveAsync_rejects_empty_key() Task
    +GetAsync_prefers_secure_storage_over_environment() Task
    +GetAsync_falls_back_to_environment_variable() Task
    +Clear_removes_key() Task
    +SettingsViewModel_saves_key_and_clears_the_entry() Task
    +SettingsViewModel_cannot_save_empty_key() void
    +SettingsViewModel_shows_error_when_saving_fails() Task
  }
  class AskTests {
    +AskAsync_puts_the_answer_on_screen() Task
    +IsLoading_is_true_only_while_waiting() Task
    +Cannot_ask_empty_question() void
    +Missing_key_shows_friendly_error() Task
    +ClientFactory_throws_when_there_is_no_key() Task
    +ClientFactory_reuses_client_for_same_key() Task
    +AskAsync_puts_the_answer_on_screen() void
    +IsLoading_is_true_only_while_waiting() void
  }
  class AskTests {
    +AskAsync_puts_the_answer_on_screen() Task
    +IsLoading_is_true_only_while_waiting() Task
    +Cannot_ask_empty_question() void
    +Missing_key_shows_friendly_error() Task
    +ClientFactory_throws_when_there_is_no_key() Task
    +ClientFactory_reuses_client_for_same_key() Task
    +AskAsync_puts_the_answer_on_screen() void
    +IsLoading_is_true_only_while_waiting() void
  }
  class TranslatorTaskTests {
    +Default_target_language_is_English() void
    +TranslateAsync_sends_text_and_language_in_the_prompt() Task
    +Empty_text_is_not_sent() Task
    +Errors_are_shown_with_AiErrors() Task
    +Default_target_language_is_English() void
    +TranslateAsync_sends_text_and_language_in_the_prompt() void
    +Empty_text_is_not_sent() void
    +Errors_are_shown_with_AiErrors() void
  }
  class TranslatorTaskTests {
    +Default_target_language_is_English() void
    +TranslateAsync_sends_text_and_language_in_the_prompt() Task
    +Empty_text_is_not_sent() Task
    +Errors_are_shown_with_AiErrors() Task
    +Default_target_language_is_English() void
    +TranslateAsync_sends_text_and_language_in_the_prompt() void
    +Empty_text_is_not_sent() void
    +Errors_are_shown_with_AiErrors() void
  }
  class ChatTests {
    +Mapper_uses_gemini_roles() void
    +Mapper_keeps_only_the_last_messages() void
    +Mapper_skips_empty_messages() void
    +SendAsync_adds_user_and_model_messages() Task
    +Whole_history_is_sent_every_time() Task
    +Error_keeps_user_message_and_shows_error() Task
    +Clear_empties_the_conversation() Task
    +Mapper_uses_gemini_roles() void
  }
  class ChatTests {
    +Mapper_uses_gemini_roles() void
    +Mapper_keeps_only_the_last_messages() void
    +Mapper_skips_empty_messages() void
    +SendAsync_adds_user_and_model_messages() Task
    +Whole_history_is_sent_every_time() Task
    +Error_keeps_user_message_and_shows_error() Task
    +Clear_empties_the_conversation() Task
    +Mapper_uses_gemini_roles() void
  }
  class PersonaTaskTests {
    +Catalog_has_at_least_three_personas_with_unique_names() void
    +ViewModel_starts_with_first_persona_selected() void
    +Selected_persona_instruction_is_sent() Task
    +Changing_persona_clears_the_conversation() Task
    +Catalog_has_at_least_three_personas_with_unique_names() void
    +ViewModel_starts_with_first_persona_selected() void
    +Selected_persona_instruction_is_sent() void
    +Changing_persona_clears_the_conversation() void
  }
  class PersonaTaskTests {
    +Catalog_has_at_least_three_personas_with_unique_names() void
    +ViewModel_starts_with_first_persona_selected() void
    +Selected_persona_instruction_is_sent() Task
    +Changing_persona_clears_the_conversation() Task
    +Catalog_has_at_least_three_personas_with_unique_names() void
    +ViewModel_starts_with_first_persona_selected() void
    +Selected_persona_instruction_is_sent() void
    +Changing_persona_clears_the_conversation() void
  }
  class StreamingTaskTests {
    +WordCount_counts_words_in_answer() Task
    +WordCount_raises_PropertyChanged_while_streaming() Task
    +ClearCommand_resets_the_screen() Task
    +WordCount_counts_words_in_answer() void
    +WordCount_raises_PropertyChanged_while_streaming() void
    +ClearCommand_resets_the_screen() void
  }
  class StreamingTaskTests {
    +WordCount_counts_words_in_answer() Task
    +WordCount_raises_PropertyChanged_while_streaming() Task
    +ClearCommand_resets_the_screen() Task
    +WordCount_counts_words_in_answer() void
    +WordCount_raises_PropertyChanged_while_streaming() void
    +ClearCommand_resets_the_screen() void
  }
  class StreamingTests {
    +Chunks_are_joined_into_the_answer() Task
    +Answer_changes_after_every_chunk() Task
    +Stop_cancels_the_stream() Task
    +Stop_is_disabled_when_not_streaming() void
    +Errors_are_shown() Task
    +Chunks_are_joined_into_the_answer() void
    +Answer_changes_after_every_chunk() void
    +Stop_cancels_the_stream() void
  }
  class StreamingTests {
    +Chunks_are_joined_into_the_answer() Task
    +Answer_changes_after_every_chunk() Task
    +Stop_cancels_the_stream() Task
    +Stop_is_disabled_when_not_streaming() void
    +Errors_are_shown() Task
    +Chunks_are_joined_into_the_answer() void
    +Answer_changes_after_every_chunk() void
    +Stop_cancels_the_stream() void
  }
  class FlashcardsTaskTests {
    +Parser_reads_cards() void
    +Parser_rejects_bad_json() void
    +Schema_requires_term_and_definition() void
    +ViewModel_creates_cards_from_topic() Task
    +Parser_reads_cards() void
    +Schema_requires_term_and_definition() void
    +ViewModel_creates_cards_from_topic() void
  }
  class FlashcardsTaskTests {
    +Parser_reads_cards() void
    +Parser_rejects_bad_json() void
    +Schema_requires_term_and_definition() void
    +ViewModel_creates_cards_from_topic() Task
    +Parser_reads_cards() void
    +Schema_requires_term_and_definition() void
    +ViewModel_creates_cards_from_topic() void
  }
  class QuizTests {
    +Parser_reads_valid_json() void
    +Parser_rejects_bad_answers() void
    +Schema_requires_all_fields() void
    +QuizService_sends_topic_and_schema() Task
    +ViewModel_fills_questions() Task
    +ViewModel_shows_error_for_invalid_json() Task
    +Parser_reads_valid_json() void
    +Schema_requires_all_fields() void
  }
  class QuizTests {
    +Parser_reads_valid_json() void
    +Parser_rejects_bad_answers() void
    +Schema_requires_all_fields() void
    +QuizService_sends_topic_and_schema() Task
    +ViewModel_fills_questions() Task
    +ViewModel_shows_error_for_invalid_json() Task
    +Parser_reads_valid_json() void
    +Schema_requires_all_fields() void
  }
  class ChatClientTests {
    +AskAsync_returns_the_chat_client_answer() Task
    +Options_come_from_settings() void
    +Chat_history_is_mapped_to_user_and_assistant() Task
    +Streaming_returns_updates() Task
    +Tools_are_passed_to_the_model() void
    +Lesson_times_tool_calculates_times() void
    +Provider_setting_chooses_the_implementation() void
    +One_instance_serves_all_three_interfaces() void
  }
  class ChatClientTests {
    +AskAsync_returns_the_chat_client_answer() Task
    +Options_come_from_settings() void
    +Chat_history_is_mapped_to_user_and_assistant() Task
    +Streaming_returns_updates() Task
    +Tools_are_passed_to_the_model() void
    +Lesson_times_tool_calculates_times() void
    +Provider_setting_chooses_the_implementation() void
    +One_instance_serves_all_three_interfaces() void
  }
  class ToolTaskTests {
    +CalculateAverage_returns_average() void
    +CalculateAverage_rejects_invalid_grades() void
    +CalculateAverage_has_a_description_for_the_model() void
    +Tool_is_registered_in_DI() void
    +CalculateAverage_returns_average() void
    +CalculateAverage_rejects_invalid_grades() void
    +CalculateAverage_has_a_description_for_the_model() void
    +Tool_is_registered_in_DI() void
  }
  class ToolTaskTests {
    +CalculateAverage_returns_average() void
    +CalculateAverage_rejects_invalid_grades() void
    +CalculateAverage_has_a_description_for_the_model() void
    +Tool_is_registered_in_DI() void
    +CalculateAverage_returns_average() void
    +CalculateAverage_rejects_invalid_grades() void
    +CalculateAverage_has_a_description_for_the_model() void
    +Tool_is_registered_in_DI() void
  }
  ContentPage <|-- MainPage
```

### פרומפט שמור ליצירת תרשים ה-UML בעיצוב גרפי:
> צור תרשים מחלקות UML תקני (UML Class Diagram) המחולק לשכבות MVVM (`Models`, `Services`, `ViewModels`, `Views`) עבור פרויקט ה-.NET MAUI, כולל קשרי ירושה (`<|--`), הכלה, והזרקת תלויות בבנאי (`..> DI`), בהתבסס על הגדרת ה-Mermaid שלעיל.
