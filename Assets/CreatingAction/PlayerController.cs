using UnityEngine;

public class PlayerController : MonoBehaviour, IResetInterface
{
    public static PlayerController playerControllerInstance;
    private Rigidbody rb;
    private Animator anime;
    private FPSController fpsController;
    public Transform cameraTransform;
    Vector3 startPosition;
    Quaternion startRotation;

    //キー入力の向き（プレイヤーから見た向き。x：右、z：前）
    //Updateでキー入力から求め、FixedUpdateでプレイヤーの向きに合わせて速度に反映する
    Vector3 inputDir;
    bool canMove;

    //プレイヤーは2.5倍の大きさのため、速さも大きめにする（遅すぎると重く感じる）
    const float moveSpeed = 2.5f;     //歩く速さ（m/s）
    const float acceleration = 10.0f; //歩き始めの加速度（m/s^2）。約0.25秒で最高速になる
    const float deceleration = 12.0f; //キーを離したときの減速度（m/s^2）。約0.2秒で止まる

    private void Awake()
    {
        if (playerControllerInstance is null)
        {
            playerControllerInstance = this;

            startPosition = transform.position;
            startRotation = transform.rotation;
        }
    }

    void Start()
    {
        rb = GetComponent<Rigidbody>();
        anime = GetComponent<Animator>();
        fpsController = GetComponent<FPSController>();

        //物理演算（1秒に50回）の合間のフレームも位置を補間する
        //補間しないと、カメラ（プレイヤーの子）が物理演算のときだけ動き、移動がカクついて見えるため
        rb.interpolation = RigidbodyInterpolation.Interpolate;

        //日本語入力（IME）がオンだとWASDのキー入力がIMEに取られて移動できなくなるため、ゲーム中は常にIMEを切る
        //（このゲームでは日本語入力を使わない。Mystery3の回答も半角英数字のみ）
        Input.imeCompositionMode = IMECompositionMode.Off;

        //摩擦のない物理マテリアルにする
        //摩擦があると、床の摩擦に移動の力が負けてフレームレートが低いときに動けなくなったり、
        //壁や家具（キャビネットや壁の棚）に斜めに当たったときに張り付いて動けなくなったりするため
        //（減速は摩擦ではなくFixedUpdateで速度を直接変えて行う）
        PhysicsMaterial noFriction = new PhysicsMaterial("PlayerNoFriction");
        noFriction.dynamicFriction = 0f;
        noFriction.staticFriction = 0f;
        noFriction.frictionCombine = PhysicsMaterialCombine.Minimum;
        GetComponent<Collider>().sharedMaterial = noFriction;
    }

    void Update()
    {
        //キーボードの入力を受け取るプログラム
        float vertical = Input.GetAxis("Vertical");
        float horizontal = Input.GetAxis("Horizontal");

        //歩くアニメーションの起動・停止
        anime.SetFloat("verticalScore", vertical);
        anime.SetFloat("horizontalScore", horizontal);

        //謎の拡大中（メインカメラ非表示中）は移動しない（回答入力のWASDで動かないようにする）
        canMove = cameraTransform.gameObject.activeInHierarchy;
        if (!canMove)
        {
            anime.SetFloat("verticalScore", 0f);
            anime.SetFloat("horizontalScore", 0f);
            inputDir = Vector3.zero;
            return;
        }

        inputDir = Vector3.zero;

        if (Input.GetKey(KeyCode.W))
        {
            inputDir += Vector3.forward;
        }

        if (Input.GetKey(KeyCode.S))
        {
            inputDir -= Vector3.forward;
        }

        if (Input.GetKey(KeyCode.D))
        {
            inputDir += Vector3.right;
        }

        if (Input.GetKey(KeyCode.A))
        {
            inputDir -= Vector3.right;
        }

        inputDir.Normalize();
    }

    //物理演算の間隔（一定）で速度を変える
    //以前はUpdateで力を加えていたため、フレームレートによって移動の力が変わり、
    //フレームレートが下がると床の摩擦に負けて移動できなくなっていた
    void FixedUpdate()
    {
        Vector3 velocity = rb.linearVelocity;
        Vector3 horizontalVelocity = new Vector3(velocity.x, 0f, velocity.z);

        //プレイヤーの向き（物理演算上の向き）に合わせて、キー入力の向きをワールドの向きに変える
        Vector3 moveDir = rb.rotation * inputDir;
        moveDir.y = 0f;
        moveDir.Normalize();

        Vector3 targetVelocity = canMove ? moveDir * moveSpeed : Vector3.zero;
        float rate = targetVelocity != Vector3.zero ? acceleration : deceleration;

        horizontalVelocity = Vector3.MoveTowards(horizontalVelocity, targetVelocity, rate * Time.fixedDeltaTime);

        rb.linearVelocity = new Vector3(horizontalVelocity.x, velocity.y, horizontalVelocity.z);
    }

    public void InitialzedObject()
    {
        // 速度を初期化
        rb.linearVelocity = Vector3.zero;
        rb.angularVelocity = Vector3.zero;
        inputDir = Vector3.zero;

        // 位置と回転を初期化
        rb.position = startPosition;
        rb.rotation = startRotation;

        //視点の向きも最初に戻す（戻さないと、FPSControllerが前の向きに回し直してしまう）
        fpsController.ResetLook(startRotation);
    }
}
