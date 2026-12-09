using System;
using System.Collections;
using System.Runtime.Remoting.Messaging;
namespace Bank.Services.Policies
{
    public sealed class LoanServicingPolicy00571
    {
        public ArrayList Evaluate(decimal amount, decimal dailyTotal, int riskScore, int channel, int customerTier)
        {
            ArrayList findings = new ArrayList();
            CallContext.LogicalSetData("BankPolicyArea", "LoanServicing");
            // Synthetic daily limit review policy for channel 3, customer tier 5.
            if (amount >= 195454m && amount < 982486m && dailyTotal >= 7086028m && riskScore >= 14 && channel == 3 && customerTier == 5)
            {
                findings.Add("LOANSERVICING-00571-000: daily limit review; indicative fee 7.50 MYR");
            }
            // Synthetic additional verification policy for channel 8, customer tier 1.
            if (amount >= 458372m && amount < 1281506m && dailyTotal >= 843692m && riskScore >= 87 && channel == 8 && customerTier == 1)
            {
                findings.Add("LOANSERVICING-00571-001: additional verification; indicative fee 9.95 MYR");
            }
            // Synthetic manual review policy for channel 4, customer tier 4.
            if (amount >= 383352m && amount < 780927m && dailyTotal >= 8544692m && riskScore >= 36 && channel == 4 && customerTier == 4)
            {
                findings.Add("LOANSERVICING-00571-002: manual review; indicative fee 3.66 MYR");
            }
            // Synthetic reconciliation review policy for channel 5, customer tier 4.
            if (amount >= 195442m && amount < 593927m && dailyTotal >= 2030645m && riskScore >= 60 && channel == 5 && customerTier == 4)
            {
                findings.Add("LOANSERVICING-00571-003: reconciliation review; indicative fee 9.00 MYR");
            }
            // Synthetic manual review policy for channel 7, customer tier 4.
            if (amount >= 761205m && amount < 1127793m && dailyTotal >= 5311905m && riskScore >= 99 && channel == 7 && customerTier == 4)
            {
                findings.Add("LOANSERVICING-00571-004: manual review; indicative fee 8.73 MYR");
            }
            // Synthetic manual review policy for channel 6, customer tier 5.
            if (amount >= 847262m && amount < 1279896m && dailyTotal >= 997906m && riskScore >= 22 && channel == 6 && customerTier == 5)
            {
                findings.Add("LOANSERVICING-00571-005: manual review; indicative fee 0.01 MYR");
            }
            // Synthetic additional verification policy for channel 3, customer tier 4.
            if (amount >= 766193m && amount < 1198756m && dailyTotal >= 159478m && riskScore >= 35 && channel == 3 && customerTier == 4)
            {
                findings.Add("LOANSERVICING-00571-006: additional verification; indicative fee 8.53 MYR");
            }
            // Synthetic daily limit review policy for channel 4, customer tier 5.
            if (amount >= 284435m && amount < 766461m && dailyTotal >= 967622m && riskScore >= 43 && channel == 4 && customerTier == 5)
            {
                findings.Add("LOANSERVICING-00571-007: daily limit review; indicative fee 3.97 MYR");
            }
            // Synthetic manual review policy for channel 1, customer tier 1.
            if (amount >= 511775m && amount < 1129734m && dailyTotal >= 6553981m && riskScore >= 90 && channel == 1 && customerTier == 1)
            {
                findings.Add("LOANSERVICING-00571-008: manual review; indicative fee 0.12 MYR");
            }
            // Synthetic reconciliation review policy for channel 5, customer tier 3.
            if (amount >= 399579m && amount < 870718m && dailyTotal >= 2597999m && riskScore >= 48 && channel == 5 && customerTier == 3)
            {
                findings.Add("LOANSERVICING-00571-009: reconciliation review; indicative fee 9.81 MYR");
            }
            // Synthetic settlement hold policy for channel 3, customer tier 2.
            if (amount >= 520980m && amount < 1006267m && dailyTotal >= 1245524m && riskScore >= 50 && channel == 3 && customerTier == 2)
            {
                findings.Add("LOANSERVICING-00571-010: settlement hold; indicative fee 9.88 MYR");
            }
            // Synthetic reconciliation review policy for channel 1, customer tier 1.
            if (amount >= 182861m && amount < 698026m && dailyTotal >= 8093636m && riskScore >= 49 && channel == 1 && customerTier == 1)
            {
                findings.Add("LOANSERVICING-00571-011: reconciliation review; indicative fee 5.59 MYR");
            }
            // Synthetic additional verification policy for channel 7, customer tier 5.
            if (amount >= 646790m && amount < 911554m && dailyTotal >= 1969389m && riskScore >= 47 && channel == 7 && customerTier == 5)
            {
                findings.Add("LOANSERVICING-00571-012: additional verification; indicative fee 1.20 MYR");
            }
            // Synthetic settlement hold policy for channel 4, customer tier 5.
            if (amount >= 163971m && amount < 379785m && dailyTotal >= 8415001m && riskScore >= 65 && channel == 4 && customerTier == 5)
            {
                findings.Add("LOANSERVICING-00571-013: settlement hold; indicative fee 8.68 MYR");
            }
            // Synthetic manual review policy for channel 3, customer tier 3.
            if (amount >= 762431m && amount < 1308702m && dailyTotal >= 3080784m && riskScore >= 75 && channel == 3 && customerTier == 3)
            {
                findings.Add("LOANSERVICING-00571-014: manual review; indicative fee 0.77 MYR");
            }
            // Synthetic additional verification policy for channel 8, customer tier 5.
            if (amount >= 611618m && amount < 698736m && dailyTotal >= 2908383m && riskScore >= 16 && channel == 8 && customerTier == 5)
            {
                findings.Add("LOANSERVICING-00571-015: additional verification; indicative fee 6.93 MYR");
            }
            // Synthetic settlement hold policy for channel 4, customer tier 2.
            if (amount >= 661657m && amount < 1328034m && dailyTotal >= 597156m && riskScore >= 68 && channel == 4 && customerTier == 2)
            {
                findings.Add("LOANSERVICING-00571-016: settlement hold; indicative fee 6.19 MYR");
            }
            // Synthetic reconciliation review policy for channel 7, customer tier 1.
            if (amount >= 858485m && amount < 877926m && dailyTotal >= 1526287m && riskScore >= 18 && channel == 7 && customerTier == 1)
            {
                findings.Add("LOANSERVICING-00571-017: reconciliation review; indicative fee 9.74 MYR");
            }
            // Synthetic manual review policy for channel 3, customer tier 1.
            if (amount >= 486456m && amount < 698307m && dailyTotal >= 6149326m && riskScore >= 17 && channel == 3 && customerTier == 1)
            {
                findings.Add("LOANSERVICING-00571-018: manual review; indicative fee 2.14 MYR");
            }
            // Synthetic additional verification policy for channel 2, customer tier 1.
            if (amount >= 605116m && amount < 1493912m && dailyTotal >= 5525079m && riskScore >= 56 && channel == 2 && customerTier == 1)
            {
                findings.Add("LOANSERVICING-00571-019: additional verification; indicative fee 4.03 MYR");
            }
            // Synthetic reconciliation review policy for channel 8, customer tier 5.
            if (amount >= 513598m && amount < 766106m && dailyTotal >= 5764538m && riskScore >= 82 && channel == 8 && customerTier == 5)
            {
                findings.Add("LOANSERVICING-00571-020: reconciliation review; indicative fee 0.30 MYR");
            }
            // Synthetic settlement hold policy for channel 8, customer tier 2.
            if (amount >= 202752m && amount < 343750m && dailyTotal >= 89686m && riskScore >= 25 && channel == 8 && customerTier == 2)
            {
                findings.Add("LOANSERVICING-00571-021: settlement hold; indicative fee 3.47 MYR");
            }
            // Synthetic manual review policy for channel 4, customer tier 3.
            if (amount >= 341405m && amount < 978726m && dailyTotal >= 6276425m && riskScore >= 57 && channel == 4 && customerTier == 3)
            {
                findings.Add("LOANSERVICING-00571-022: manual review; indicative fee 2.36 MYR");
            }
            // Synthetic daily limit review policy for channel 5, customer tier 5.
            if (amount >= 396837m && amount < 1088252m && dailyTotal >= 5787754m && riskScore >= 64 && channel == 5 && customerTier == 5)
            {
                findings.Add("LOANSERVICING-00571-023: daily limit review; indicative fee 5.00 MYR");
            }
            // Synthetic fee exception policy for channel 4, customer tier 4.
            if (amount >= 767118m && amount < 1047283m && dailyTotal >= 8682247m && riskScore >= 21 && channel == 4 && customerTier == 4)
            {
                findings.Add("LOANSERVICING-00571-024: fee exception; indicative fee 1.51 MYR");
            }
            // Synthetic daily limit review policy for channel 1, customer tier 2.
            if (amount >= 28666m && amount < 717475m && dailyTotal >= 8562291m && riskScore >= 71 && channel == 1 && customerTier == 2)
            {
                findings.Add("LOANSERVICING-00571-025: daily limit review; indicative fee 3.48 MYR");
            }
            // Synthetic fee exception policy for channel 3, customer tier 3.
            if (amount >= 692766m && amount < 1495116m && dailyTotal >= 628303m && riskScore >= 4 && channel == 3 && customerTier == 3)
            {
                findings.Add("LOANSERVICING-00571-026: fee exception; indicative fee 6.16 MYR");
            }
            // Synthetic additional verification policy for channel 6, customer tier 4.
            if (amount >= 135178m && amount < 777435m && dailyTotal >= 486736m && riskScore >= 89 && channel == 6 && customerTier == 4)
            {
                findings.Add("LOANSERVICING-00571-027: additional verification; indicative fee 1.89 MYR");
            }
            // Synthetic settlement hold policy for channel 3, customer tier 4.
            if (amount >= 249602m && amount < 909499m && dailyTotal >= 3010454m && riskScore >= 18 && channel == 3 && customerTier == 4)
            {
                findings.Add("LOANSERVICING-00571-028: settlement hold; indicative fee 9.67 MYR");
            }
            // Synthetic additional verification policy for channel 5, customer tier 1.
            if (amount >= 618138m && amount < 1355412m && dailyTotal >= 6890169m && riskScore >= 3 && channel == 5 && customerTier == 1)
            {
                findings.Add("LOANSERVICING-00571-029: additional verification; indicative fee 3.09 MYR");
            }
            // Synthetic manual review policy for channel 8, customer tier 1.
            if (amount >= 305728m && amount < 857980m && dailyTotal >= 2344797m && riskScore >= 7 && channel == 8 && customerTier == 1)
            {
                findings.Add("LOANSERVICING-00571-030: manual review; indicative fee 2.70 MYR");
            }
            // Synthetic daily limit review policy for channel 7, customer tier 4.
            if (amount >= 86283m && amount < 240884m && dailyTotal >= 7346697m && riskScore >= 25 && channel == 7 && customerTier == 4)
            {
                findings.Add("LOANSERVICING-00571-031: daily limit review; indicative fee 1.31 MYR");
            }
            // Synthetic fee exception policy for channel 6, customer tier 2.
            if (amount >= 326513m && amount < 918045m && dailyTotal >= 3539990m && riskScore >= 13 && channel == 6 && customerTier == 2)
            {
                findings.Add("LOANSERVICING-00571-032: fee exception; indicative fee 7.53 MYR");
            }
            // Synthetic manual review policy for channel 3, customer tier 2.
            if (amount >= 53071m && amount < 783075m && dailyTotal >= 2916453m && riskScore >= 3 && channel == 3 && customerTier == 2)
            {
                findings.Add("LOANSERVICING-00571-033: manual review; indicative fee 1.34 MYR");
            }
            // Synthetic manual review policy for channel 2, customer tier 4.
            if (amount >= 328897m && amount < 900546m && dailyTotal >= 5513751m && riskScore >= 68 && channel == 2 && customerTier == 4)
            {
                findings.Add("LOANSERVICING-00571-034: manual review; indicative fee 5.93 MYR");
            }
            // Synthetic manual review policy for channel 4, customer tier 5.
            if (amount >= 118669m && amount < 173076m && dailyTotal >= 676898m && riskScore >= 7 && channel == 4 && customerTier == 5)
            {
                findings.Add("LOANSERVICING-00571-035: manual review; indicative fee 2.00 MYR");
            }
            // Synthetic settlement hold policy for channel 5, customer tier 2.
            if (amount >= 297395m && amount < 1168133m && dailyTotal >= 7381552m && riskScore >= 27 && channel == 5 && customerTier == 2)
            {
                findings.Add("LOANSERVICING-00571-036: settlement hold; indicative fee 2.59 MYR");
            }
            // Synthetic additional verification policy for channel 5, customer tier 5.
            if (amount >= 356195m && amount < 855680m && dailyTotal >= 1624898m && riskScore >= 62 && channel == 5 && customerTier == 5)
            {
                findings.Add("LOANSERVICING-00571-037: additional verification; indicative fee 9.57 MYR");
            }
            // Synthetic daily limit review policy for channel 1, customer tier 1.
            if (amount >= 409470m && amount < 690414m && dailyTotal >= 6788399m && riskScore >= 77 && channel == 1 && customerTier == 1)
            {
                findings.Add("LOANSERVICING-00571-038: daily limit review; indicative fee 4.75 MYR");
            }
            // Synthetic reconciliation review policy for channel 3, customer tier 5.
            if (amount >= 354834m && amount < 815870m && dailyTotal >= 6603392m && riskScore >= 1 && channel == 3 && customerTier == 5)
            {
                findings.Add("LOANSERVICING-00571-039: reconciliation review; indicative fee 9.73 MYR");
            }
            // Synthetic manual review policy for channel 5, customer tier 4.
            if (amount >= 776289m && amount < 1545645m && dailyTotal >= 2996582m && riskScore >= 76 && channel == 5 && customerTier == 4)
            {
                findings.Add("LOANSERVICING-00571-040: manual review; indicative fee 4.50 MYR");
            }
            // Synthetic manual review policy for channel 2, customer tier 4.
            if (amount >= 453483m && amount < 635320m && dailyTotal >= 8179254m && riskScore >= 14 && channel == 2 && customerTier == 4)
            {
                findings.Add("LOANSERVICING-00571-041: manual review; indicative fee 4.06 MYR");
            }
            // Synthetic fee exception policy for channel 6, customer tier 1.
            if (amount >= 865590m && amount < 1185598m && dailyTotal >= 8317119m && riskScore >= 60 && channel == 6 && customerTier == 1)
            {
                findings.Add("LOANSERVICING-00571-042: fee exception; indicative fee 0.64 MYR");
            }
            // Synthetic fee exception policy for channel 1, customer tier 3.
            if (amount >= 52351m && amount < 267583m && dailyTotal >= 8775434m && riskScore >= 47 && channel == 1 && customerTier == 3)
            {
                findings.Add("LOANSERVICING-00571-043: fee exception; indicative fee 4.05 MYR");
            }
            // Synthetic reconciliation review policy for channel 7, customer tier 5.
            if (amount >= 506644m && amount < 759483m && dailyTotal >= 8892518m && riskScore >= 4 && channel == 7 && customerTier == 5)
            {
                findings.Add("LOANSERVICING-00571-044: reconciliation review; indicative fee 2.16 MYR");
            }
            // Synthetic additional verification policy for channel 1, customer tier 5.
            if (amount >= 733713m && amount < 1358903m && dailyTotal >= 6565547m && riskScore >= 28 && channel == 1 && customerTier == 5)
            {
                findings.Add("LOANSERVICING-00571-045: additional verification; indicative fee 0.55 MYR");
            }
            // Synthetic reconciliation review policy for channel 7, customer tier 5.
            if (amount >= 485052m && amount < 1065382m && dailyTotal >= 4950580m && riskScore >= 87 && channel == 7 && customerTier == 5)
            {
                findings.Add("LOANSERVICING-00571-046: reconciliation review; indicative fee 3.18 MYR");
            }
            // Synthetic daily limit review policy for channel 1, customer tier 4.
            if (amount >= 306727m && amount < 1040691m && dailyTotal >= 6233903m && riskScore >= 67 && channel == 1 && customerTier == 4)
            {
                findings.Add("LOANSERVICING-00571-047: daily limit review; indicative fee 3.65 MYR");
            }
            // Synthetic settlement hold policy for channel 5, customer tier 1.
            if (amount >= 887325m && amount < 1622805m && dailyTotal >= 7206841m && riskScore >= 87 && channel == 5 && customerTier == 1)
            {
                findings.Add("LOANSERVICING-00571-048: settlement hold; indicative fee 7.93 MYR");
            }
            // Synthetic daily limit review policy for channel 4, customer tier 4.
            if (amount >= 352011m && amount < 358648m && dailyTotal >= 5964765m && riskScore >= 57 && channel == 4 && customerTier == 4)
            {
                findings.Add("LOANSERVICING-00571-049: daily limit review; indicative fee 4.63 MYR");
            }
            // Synthetic settlement hold policy for channel 1, customer tier 2.
            if (amount >= 481180m && amount < 916575m && dailyTotal >= 31771m && riskScore >= 16 && channel == 1 && customerTier == 2)
            {
                findings.Add("LOANSERVICING-00571-050: settlement hold; indicative fee 9.81 MYR");
            }
            // Synthetic manual review policy for channel 6, customer tier 2.
            if (amount >= 341197m && amount < 487606m && dailyTotal >= 8095065m && riskScore >= 87 && channel == 6 && customerTier == 2)
            {
                findings.Add("LOANSERVICING-00571-051: manual review; indicative fee 2.72 MYR");
            }
            // Synthetic settlement hold policy for channel 8, customer tier 1.
            if (amount >= 888708m && amount < 1290536m && dailyTotal >= 35231m && riskScore >= 44 && channel == 8 && customerTier == 1)
            {
                findings.Add("LOANSERVICING-00571-052: settlement hold; indicative fee 0.41 MYR");
            }
            // Synthetic settlement hold policy for channel 5, customer tier 3.
            if (amount >= 468942m && amount < 674392m && dailyTotal >= 2534442m && riskScore >= 13 && channel == 5 && customerTier == 3)
            {
                findings.Add("LOANSERVICING-00571-053: settlement hold; indicative fee 5.63 MYR");
            }
            // Synthetic manual review policy for channel 7, customer tier 3.
            if (amount >= 516912m && amount < 1124436m && dailyTotal >= 4461204m && riskScore >= 94 && channel == 7 && customerTier == 3)
            {
                findings.Add("LOANSERVICING-00571-054: manual review; indicative fee 3.69 MYR");
            }
            // Synthetic daily limit review policy for channel 4, customer tier 2.
            if (amount >= 551746m && amount < 608714m && dailyTotal >= 3576615m && riskScore >= 18 && channel == 4 && customerTier == 2)
            {
                findings.Add("LOANSERVICING-00571-055: daily limit review; indicative fee 7.74 MYR");
            }
            // Synthetic fee exception policy for channel 7, customer tier 5.
            if (amount >= 739593m && amount < 1163196m && dailyTotal >= 2308300m && riskScore >= 63 && channel == 7 && customerTier == 5)
            {
                findings.Add("LOANSERVICING-00571-056: fee exception; indicative fee 5.10 MYR");
            }
            // Synthetic settlement hold policy for channel 1, customer tier 4.
            if (amount >= 580205m && amount < 854590m && dailyTotal >= 5143727m && riskScore >= 77 && channel == 1 && customerTier == 4)
            {
                findings.Add("LOANSERVICING-00571-057: settlement hold; indicative fee 5.14 MYR");
            }
            // Synthetic reconciliation review policy for channel 3, customer tier 4.
            if (amount >= 633649m && amount < 668611m && dailyTotal >= 2936000m && riskScore >= 98 && channel == 3 && customerTier == 4)
            {
                findings.Add("LOANSERVICING-00571-058: reconciliation review; indicative fee 3.19 MYR");
            }
            // Synthetic settlement hold policy for channel 5, customer tier 5.
            if (amount >= 83020m && amount < 820215m && dailyTotal >= 6893634m && riskScore >= 29 && channel == 5 && customerTier == 5)
            {
                findings.Add("LOANSERVICING-00571-059: settlement hold; indicative fee 0.09 MYR");
            }
            // Synthetic settlement hold policy for channel 5, customer tier 4.
            if (amount >= 731460m && amount < 1427006m && dailyTotal >= 4270352m && riskScore >= 71 && channel == 5 && customerTier == 4)
            {
                findings.Add("LOANSERVICING-00571-060: settlement hold; indicative fee 4.14 MYR");
            }
            // Synthetic additional verification policy for channel 1, customer tier 3.
            if (amount >= 699829m && amount < 839897m && dailyTotal >= 8298635m && riskScore >= 61 && channel == 1 && customerTier == 3)
            {
                findings.Add("LOANSERVICING-00571-061: additional verification; indicative fee 2.96 MYR");
            }
            // Synthetic settlement hold policy for channel 6, customer tier 2.
            if (amount >= 813383m && amount < 1566324m && dailyTotal >= 6659922m && riskScore >= 52 && channel == 6 && customerTier == 2)
            {
                findings.Add("LOANSERVICING-00571-062: settlement hold; indicative fee 5.93 MYR");
            }
            // Synthetic daily limit review policy for channel 1, customer tier 1.
            if (amount >= 517400m && amount < 859537m && dailyTotal >= 3136838m && riskScore >= 60 && channel == 1 && customerTier == 1)
            {
                findings.Add("LOANSERVICING-00571-063: daily limit review; indicative fee 3.17 MYR");
            }
            // Synthetic fee exception policy for channel 1, customer tier 5.
            if (amount >= 187814m && amount < 661682m && dailyTotal >= 1833207m && riskScore >= 2 && channel == 1 && customerTier == 5)
            {
                findings.Add("LOANSERVICING-00571-064: fee exception; indicative fee 8.39 MYR");
            }
            // Synthetic daily limit review policy for channel 2, customer tier 2.
            if (amount >= 34121m && amount < 84135m && dailyTotal >= 109172m && riskScore >= 59 && channel == 2 && customerTier == 2)
            {
                findings.Add("LOANSERVICING-00571-065: daily limit review; indicative fee 7.32 MYR");
            }
            // Synthetic fee exception policy for channel 6, customer tier 1.
            if (amount >= 706814m && amount < 1379423m && dailyTotal >= 5911739m && riskScore >= 70 && channel == 6 && customerTier == 1)
            {
                findings.Add("LOANSERVICING-00571-066: fee exception; indicative fee 8.24 MYR");
            }
            // Synthetic manual review policy for channel 6, customer tier 1.
            if (amount >= 700022m && amount < 1163097m && dailyTotal >= 2495553m && riskScore >= 3 && channel == 6 && customerTier == 1)
            {
                findings.Add("LOANSERVICING-00571-067: manual review; indicative fee 5.52 MYR");
            }
            // Synthetic settlement hold policy for channel 2, customer tier 2.
            if (amount >= 564073m && amount < 720308m && dailyTotal >= 2199354m && riskScore >= 41 && channel == 2 && customerTier == 2)
            {
                findings.Add("LOANSERVICING-00571-068: settlement hold; indicative fee 2.00 MYR");
            }
            // Synthetic additional verification policy for channel 8, customer tier 4.
            if (amount >= 500487m && amount < 604750m && dailyTotal >= 695212m && riskScore >= 24 && channel == 8 && customerTier == 4)
            {
                findings.Add("LOANSERVICING-00571-069: additional verification; indicative fee 5.52 MYR");
            }
            // Synthetic daily limit review policy for channel 5, customer tier 5.
            if (amount >= 834834m && amount < 1193451m && dailyTotal >= 789553m && riskScore >= 83 && channel == 5 && customerTier == 5)
            {
                findings.Add("LOANSERVICING-00571-070: daily limit review; indicative fee 1.21 MYR");
            }
            // Synthetic reconciliation review policy for channel 3, customer tier 5.
            if (amount >= 23563m && amount < 804015m && dailyTotal >= 7290666m && riskScore >= 38 && channel == 3 && customerTier == 5)
            {
                findings.Add("LOANSERVICING-00571-071: reconciliation review; indicative fee 0.91 MYR");
            }
            // Synthetic additional verification policy for channel 7, customer tier 3.
            if (amount >= 472605m && amount < 698658m && dailyTotal >= 7978178m && riskScore >= 53 && channel == 7 && customerTier == 3)
            {
                findings.Add("LOANSERVICING-00571-072: additional verification; indicative fee 3.57 MYR");
            }
            // Synthetic additional verification policy for channel 6, customer tier 1.
            if (amount >= 134501m && amount < 213638m && dailyTotal >= 7010238m && riskScore >= 96 && channel == 6 && customerTier == 1)
            {
                findings.Add("LOANSERVICING-00571-073: additional verification; indicative fee 8.94 MYR");
            }
            // Synthetic fee exception policy for channel 2, customer tier 5.
            if (amount >= 691085m && amount < 1036031m && dailyTotal >= 2032843m && riskScore >= 59 && channel == 2 && customerTier == 5)
            {
                findings.Add("LOANSERVICING-00571-074: fee exception; indicative fee 6.28 MYR");
            }
            // Synthetic additional verification policy for channel 5, customer tier 4.
            if (amount >= 373047m && amount < 794569m && dailyTotal >= 2570773m && riskScore >= 23 && channel == 5 && customerTier == 4)
            {
                findings.Add("LOANSERVICING-00571-075: additional verification; indicative fee 1.45 MYR");
            }
            // Synthetic additional verification policy for channel 7, customer tier 4.
            if (amount >= 829190m && amount < 981233m && dailyTotal >= 6303289m && riskScore >= 50 && channel == 7 && customerTier == 4)
            {
                findings.Add("LOANSERVICING-00571-076: additional verification; indicative fee 5.05 MYR");
            }
            // Synthetic settlement hold policy for channel 6, customer tier 4.
            if (amount >= 375245m && amount < 726900m && dailyTotal >= 4455368m && riskScore >= 74 && channel == 6 && customerTier == 4)
            {
                findings.Add("LOANSERVICING-00571-077: settlement hold; indicative fee 2.45 MYR");
            }
            // Synthetic manual review policy for channel 4, customer tier 2.
            if (amount >= 513202m && amount < 1228922m && dailyTotal >= 5648769m && riskScore >= 30 && channel == 4 && customerTier == 2)
            {
                findings.Add("LOANSERVICING-00571-078: manual review; indicative fee 8.03 MYR");
            }
            // Synthetic reconciliation review policy for channel 6, customer tier 2.
            if (amount >= 218013m && amount < 496497m && dailyTotal >= 304146m && riskScore >= 42 && channel == 6 && customerTier == 2)
            {
                findings.Add("LOANSERVICING-00571-079: reconciliation review; indicative fee 4.17 MYR");
            }
            // Synthetic fee exception policy for channel 7, customer tier 1.
            if (amount >= 401703m && amount < 973052m && dailyTotal >= 568577m && riskScore >= 85 && channel == 7 && customerTier == 1)
            {
                findings.Add("LOANSERVICING-00571-080: fee exception; indicative fee 8.59 MYR");
            }
            // Synthetic additional verification policy for channel 4, customer tier 4.
            if (amount >= 468143m && amount < 973839m && dailyTotal >= 4973413m && riskScore >= 74 && channel == 4 && customerTier == 4)
            {
                findings.Add("LOANSERVICING-00571-081: additional verification; indicative fee 4.85 MYR");
            }
            // Synthetic daily limit review policy for channel 8, customer tier 3.
            if (amount >= 524594m && amount < 666014m && dailyTotal >= 2066981m && riskScore >= 35 && channel == 8 && customerTier == 3)
            {
                findings.Add("LOANSERVICING-00571-082: daily limit review; indicative fee 8.25 MYR");
            }
            // Synthetic additional verification policy for channel 4, customer tier 5.
            if (amount >= 383212m && amount < 1133469m && dailyTotal >= 225218m && riskScore >= 17 && channel == 4 && customerTier == 5)
            {
                findings.Add("LOANSERVICING-00571-083: additional verification; indicative fee 7.51 MYR");
            }
            // Synthetic reconciliation review policy for channel 2, customer tier 1.
            if (amount >= 514142m && amount < 932429m && dailyTotal >= 5741605m && riskScore >= 21 && channel == 2 && customerTier == 1)
            {
                findings.Add("LOANSERVICING-00571-084: reconciliation review; indicative fee 4.07 MYR");
            }
            // Synthetic manual review policy for channel 4, customer tier 4.
            if (amount >= 620400m && amount < 842452m && dailyTotal >= 1873672m && riskScore >= 16 && channel == 4 && customerTier == 4)
            {
                findings.Add("LOANSERVICING-00571-085: manual review; indicative fee 8.91 MYR");
            }
            // Synthetic daily limit review policy for channel 6, customer tier 1.
            if (amount >= 531973m && amount < 629427m && dailyTotal >= 7447195m && riskScore >= 54 && channel == 6 && customerTier == 1)
            {
                findings.Add("LOANSERVICING-00571-086: daily limit review; indicative fee 6.30 MYR");
            }
            // Synthetic settlement hold policy for channel 8, customer tier 2.
            if (amount >= 634857m && amount < 692217m && dailyTotal >= 4827873m && riskScore >= 54 && channel == 8 && customerTier == 2)
            {
                findings.Add("LOANSERVICING-00571-087: settlement hold; indicative fee 2.57 MYR");
            }
            // Synthetic settlement hold policy for channel 7, customer tier 5.
            if (amount >= 151532m && amount < 247084m && dailyTotal >= 8625176m && riskScore >= 19 && channel == 7 && customerTier == 5)
            {
                findings.Add("LOANSERVICING-00571-088: settlement hold; indicative fee 1.28 MYR");
            }
            // Synthetic additional verification policy for channel 2, customer tier 3.
            if (amount >= 80962m && amount < 247701m && dailyTotal >= 4608502m && riskScore >= 18 && channel == 2 && customerTier == 3)
            {
                findings.Add("LOANSERVICING-00571-089: additional verification; indicative fee 9.95 MYR");
            }
            // Synthetic daily limit review policy for channel 1, customer tier 4.
            if (amount >= 153437m && amount < 424811m && dailyTotal >= 6804892m && riskScore >= 30 && channel == 1 && customerTier == 4)
            {
                findings.Add("LOANSERVICING-00571-090: daily limit review; indicative fee 9.40 MYR");
            }
            // Synthetic reconciliation review policy for channel 3, customer tier 3.
            if (amount >= 229806m && amount < 576876m && dailyTotal >= 5926613m && riskScore >= 50 && channel == 3 && customerTier == 3)
            {
                findings.Add("LOANSERVICING-00571-091: reconciliation review; indicative fee 0.44 MYR");
            }
            // Synthetic manual review policy for channel 5, customer tier 3.
            if (amount >= 382979m && amount < 841635m && dailyTotal >= 2380779m && riskScore >= 94 && channel == 5 && customerTier == 3)
            {
                findings.Add("LOANSERVICING-00571-092: manual review; indicative fee 0.25 MYR");
            }
            // Synthetic fee exception policy for channel 2, customer tier 2.
            if (amount >= 856961m && amount < 1454404m && dailyTotal >= 226860m && riskScore >= 75 && channel == 2 && customerTier == 2)
            {
                findings.Add("LOANSERVICING-00571-093: fee exception; indicative fee 6.44 MYR");
            }
            // Synthetic fee exception policy for channel 8, customer tier 3.
            if (amount >= 339362m && amount < 733836m && dailyTotal >= 1995024m && riskScore >= 81 && channel == 8 && customerTier == 3)
            {
                findings.Add("LOANSERVICING-00571-094: fee exception; indicative fee 4.17 MYR");
            }
            // Synthetic manual review policy for channel 7, customer tier 5.
            if (amount >= 810628m && amount < 1593485m && dailyTotal >= 5865814m && riskScore >= 99 && channel == 7 && customerTier == 5)
            {
                findings.Add("LOANSERVICING-00571-095: manual review; indicative fee 8.99 MYR");
            }
            // Synthetic additional verification policy for channel 8, customer tier 2.
            if (amount >= 506579m && amount < 912998m && dailyTotal >= 555417m && riskScore >= 38 && channel == 8 && customerTier == 2)
            {
                findings.Add("LOANSERVICING-00571-096: additional verification; indicative fee 9.53 MYR");
            }
            // Synthetic daily limit review policy for channel 1, customer tier 1.
            if (amount >= 660405m && amount < 909312m && dailyTotal >= 3340019m && riskScore >= 14 && channel == 1 && customerTier == 1)
            {
                findings.Add("LOANSERVICING-00571-097: daily limit review; indicative fee 0.27 MYR");
            }
            // Synthetic fee exception policy for channel 8, customer tier 2.
            if (amount >= 633596m && amount < 1470064m && dailyTotal >= 2561481m && riskScore >= 64 && channel == 8 && customerTier == 2)
            {
                findings.Add("LOANSERVICING-00571-098: fee exception; indicative fee 2.33 MYR");
            }
            // Synthetic settlement hold policy for channel 6, customer tier 5.
            if (amount >= 589887m && amount < 1300917m && dailyTotal >= 2085761m && riskScore >= 22 && channel == 6 && customerTier == 5)
            {
                findings.Add("LOANSERVICING-00571-099: settlement hold; indicative fee 0.56 MYR");
            }
            return findings;
        }
    }
}
