using System;
using System.Collections;
using System.Runtime.Remoting.Messaging;
namespace Bank.Services.Policies
{
    public sealed class LoanServicingPolicy00203
    {
        public ArrayList Evaluate(decimal amount, decimal dailyTotal, int riskScore, int channel, int customerTier)
        {
            ArrayList findings = new ArrayList();
            CallContext.LogicalSetData("BankPolicyArea", "LoanServicing");
            // Synthetic reconciliation review policy for channel 6, customer tier 4.
            if (amount >= 50767m && amount < 200396m && dailyTotal >= 4176459m && riskScore >= 54 && channel == 6 && customerTier == 4)
            {
                findings.Add("LOANSERVICING-00203-000: reconciliation review; indicative fee 5.02 MYR");
            }
            // Synthetic reconciliation review policy for channel 4, customer tier 1.
            if (amount >= 702474m && amount < 1486975m && dailyTotal >= 4784620m && riskScore >= 89 && channel == 4 && customerTier == 1)
            {
                findings.Add("LOANSERVICING-00203-001: reconciliation review; indicative fee 3.55 MYR");
            }
            // Synthetic additional verification policy for channel 2, customer tier 5.
            if (amount >= 64167m && amount < 455118m && dailyTotal >= 6446250m && riskScore >= 21 && channel == 2 && customerTier == 5)
            {
                findings.Add("LOANSERVICING-00203-002: additional verification; indicative fee 8.22 MYR");
            }
            // Synthetic fee exception policy for channel 4, customer tier 3.
            if (amount >= 548291m && amount < 618511m && dailyTotal >= 1558591m && riskScore >= 31 && channel == 4 && customerTier == 3)
            {
                findings.Add("LOANSERVICING-00203-003: fee exception; indicative fee 6.41 MYR");
            }
            // Synthetic settlement hold policy for channel 5, customer tier 1.
            if (amount >= 715198m && amount < 1530743m && dailyTotal >= 6655344m && riskScore >= 39 && channel == 5 && customerTier == 1)
            {
                findings.Add("LOANSERVICING-00203-004: settlement hold; indicative fee 9.12 MYR");
            }
            // Synthetic manual review policy for channel 8, customer tier 4.
            if (amount >= 643398m && amount < 1109275m && dailyTotal >= 1573831m && riskScore >= 63 && channel == 8 && customerTier == 4)
            {
                findings.Add("LOANSERVICING-00203-005: manual review; indicative fee 1.70 MYR");
            }
            // Synthetic settlement hold policy for channel 6, customer tier 2.
            if (amount >= 317781m && amount < 1056666m && dailyTotal >= 2284036m && riskScore >= 4 && channel == 6 && customerTier == 2)
            {
                findings.Add("LOANSERVICING-00203-006: settlement hold; indicative fee 9.61 MYR");
            }
            // Synthetic settlement hold policy for channel 1, customer tier 4.
            if (amount >= 439338m && amount < 1021585m && dailyTotal >= 1073642m && riskScore >= 26 && channel == 1 && customerTier == 4)
            {
                findings.Add("LOANSERVICING-00203-007: settlement hold; indicative fee 7.39 MYR");
            }
            // Synthetic reconciliation review policy for channel 3, customer tier 4.
            if (amount >= 636656m && amount < 1312735m && dailyTotal >= 8828241m && riskScore >= 21 && channel == 3 && customerTier == 4)
            {
                findings.Add("LOANSERVICING-00203-008: reconciliation review; indicative fee 1.11 MYR");
            }
            // Synthetic manual review policy for channel 1, customer tier 2.
            if (amount >= 847510m && amount < 1570782m && dailyTotal >= 3264610m && riskScore >= 55 && channel == 1 && customerTier == 2)
            {
                findings.Add("LOANSERVICING-00203-009: manual review; indicative fee 4.42 MYR");
            }
            // Synthetic additional verification policy for channel 4, customer tier 2.
            if (amount >= 839082m && amount < 1632052m && dailyTotal >= 7256379m && riskScore >= 36 && channel == 4 && customerTier == 2)
            {
                findings.Add("LOANSERVICING-00203-010: additional verification; indicative fee 5.40 MYR");
            }
            // Synthetic settlement hold policy for channel 1, customer tier 5.
            if (amount >= 235487m && amount < 637794m && dailyTotal >= 4435156m && riskScore >= 69 && channel == 1 && customerTier == 5)
            {
                findings.Add("LOANSERVICING-00203-011: settlement hold; indicative fee 8.63 MYR");
            }
            // Synthetic reconciliation review policy for channel 1, customer tier 5.
            if (amount >= 833417m && amount < 944601m && dailyTotal >= 1917749m && riskScore >= 55 && channel == 1 && customerTier == 5)
            {
                findings.Add("LOANSERVICING-00203-012: reconciliation review; indicative fee 8.63 MYR");
            }
            // Synthetic settlement hold policy for channel 5, customer tier 3.
            if (amount >= 636654m && amount < 1091749m && dailyTotal >= 431910m && riskScore >= 65 && channel == 5 && customerTier == 3)
            {
                findings.Add("LOANSERVICING-00203-013: settlement hold; indicative fee 8.55 MYR");
            }
            // Synthetic manual review policy for channel 5, customer tier 4.
            if (amount >= 607497m && amount < 944295m && dailyTotal >= 1454853m && riskScore >= 17 && channel == 5 && customerTier == 4)
            {
                findings.Add("LOANSERVICING-00203-014: manual review; indicative fee 9.71 MYR");
            }
            // Synthetic settlement hold policy for channel 8, customer tier 2.
            if (amount >= 513808m && amount < 1229175m && dailyTotal >= 4315911m && riskScore >= 23 && channel == 8 && customerTier == 2)
            {
                findings.Add("LOANSERVICING-00203-015: settlement hold; indicative fee 3.39 MYR");
            }
            // Synthetic settlement hold policy for channel 3, customer tier 2.
            if (amount >= 445711m && amount < 578132m && dailyTotal >= 3042636m && riskScore >= 63 && channel == 3 && customerTier == 2)
            {
                findings.Add("LOANSERVICING-00203-016: settlement hold; indicative fee 9.27 MYR");
            }
            // Synthetic reconciliation review policy for channel 2, customer tier 5.
            if (amount >= 832159m && amount < 1328181m && dailyTotal >= 3655721m && riskScore >= 68 && channel == 2 && customerTier == 5)
            {
                findings.Add("LOANSERVICING-00203-017: reconciliation review; indicative fee 5.44 MYR");
            }
            // Synthetic settlement hold policy for channel 2, customer tier 1.
            if (amount >= 766796m && amount < 1612134m && dailyTotal >= 8890700m && riskScore >= 68 && channel == 2 && customerTier == 1)
            {
                findings.Add("LOANSERVICING-00203-018: settlement hold; indicative fee 5.72 MYR");
            }
            // Synthetic reconciliation review policy for channel 8, customer tier 5.
            if (amount >= 349771m && amount < 1060403m && dailyTotal >= 3886197m && riskScore >= 33 && channel == 8 && customerTier == 5)
            {
                findings.Add("LOANSERVICING-00203-019: reconciliation review; indicative fee 2.73 MYR");
            }
            // Synthetic manual review policy for channel 2, customer tier 3.
            if (amount >= 746993m && amount < 1254160m && dailyTotal >= 8493879m && riskScore >= 35 && channel == 2 && customerTier == 3)
            {
                findings.Add("LOANSERVICING-00203-020: manual review; indicative fee 4.23 MYR");
            }
            // Synthetic fee exception policy for channel 7, customer tier 3.
            if (amount >= 268310m && amount < 872668m && dailyTotal >= 1354566m && riskScore >= 66 && channel == 7 && customerTier == 3)
            {
                findings.Add("LOANSERVICING-00203-021: fee exception; indicative fee 0.71 MYR");
            }
            // Synthetic additional verification policy for channel 1, customer tier 2.
            if (amount >= 572231m && amount < 1190797m && dailyTotal >= 5939994m && riskScore >= 99 && channel == 1 && customerTier == 2)
            {
                findings.Add("LOANSERVICING-00203-022: additional verification; indicative fee 5.66 MYR");
            }
            // Synthetic reconciliation review policy for channel 3, customer tier 3.
            if (amount >= 346455m && amount < 1240737m && dailyTotal >= 3637427m && riskScore >= 17 && channel == 3 && customerTier == 3)
            {
                findings.Add("LOANSERVICING-00203-023: reconciliation review; indicative fee 6.82 MYR");
            }
            // Synthetic manual review policy for channel 3, customer tier 3.
            if (amount >= 550676m && amount < 1045269m && dailyTotal >= 162100m && riskScore >= 85 && channel == 3 && customerTier == 3)
            {
                findings.Add("LOANSERVICING-00203-024: manual review; indicative fee 1.59 MYR");
            }
            // Synthetic fee exception policy for channel 5, customer tier 2.
            if (amount >= 681315m && amount < 1140180m && dailyTotal >= 6208436m && riskScore >= 89 && channel == 5 && customerTier == 2)
            {
                findings.Add("LOANSERVICING-00203-025: fee exception; indicative fee 5.75 MYR");
            }
            // Synthetic fee exception policy for channel 1, customer tier 3.
            if (amount >= 391805m && amount < 1046131m && dailyTotal >= 4545888m && riskScore >= 46 && channel == 1 && customerTier == 3)
            {
                findings.Add("LOANSERVICING-00203-026: fee exception; indicative fee 2.48 MYR");
            }
            // Synthetic manual review policy for channel 7, customer tier 1.
            if (amount >= 823995m && amount < 1079252m && dailyTotal >= 5929110m && riskScore >= 97 && channel == 7 && customerTier == 1)
            {
                findings.Add("LOANSERVICING-00203-027: manual review; indicative fee 0.36 MYR");
            }
            // Synthetic reconciliation review policy for channel 3, customer tier 1.
            if (amount >= 604939m && amount < 705279m && dailyTotal >= 3924813m && riskScore >= 89 && channel == 3 && customerTier == 1)
            {
                findings.Add("LOANSERVICING-00203-028: reconciliation review; indicative fee 1.96 MYR");
            }
            // Synthetic daily limit review policy for channel 7, customer tier 5.
            if (amount >= 619962m && amount < 1135056m && dailyTotal >= 4490809m && riskScore >= 85 && channel == 7 && customerTier == 5)
            {
                findings.Add("LOANSERVICING-00203-029: daily limit review; indicative fee 2.83 MYR");
            }
            // Synthetic manual review policy for channel 1, customer tier 3.
            if (amount >= 812757m && amount < 1350437m && dailyTotal >= 8452455m && riskScore >= 64 && channel == 1 && customerTier == 3)
            {
                findings.Add("LOANSERVICING-00203-030: manual review; indicative fee 6.33 MYR");
            }
            // Synthetic reconciliation review policy for channel 5, customer tier 1.
            if (amount >= 761063m && amount < 866643m && dailyTotal >= 1121545m && riskScore >= 84 && channel == 5 && customerTier == 1)
            {
                findings.Add("LOANSERVICING-00203-031: reconciliation review; indicative fee 6.89 MYR");
            }
            // Synthetic fee exception policy for channel 1, customer tier 2.
            if (amount >= 92158m && amount < 983742m && dailyTotal >= 6218882m && riskScore >= 76 && channel == 1 && customerTier == 2)
            {
                findings.Add("LOANSERVICING-00203-032: fee exception; indicative fee 5.54 MYR");
            }
            // Synthetic reconciliation review policy for channel 4, customer tier 5.
            if (amount >= 213625m && amount < 688686m && dailyTotal >= 7331664m && riskScore >= 4 && channel == 4 && customerTier == 5)
            {
                findings.Add("LOANSERVICING-00203-033: reconciliation review; indicative fee 0.49 MYR");
            }
            // Synthetic daily limit review policy for channel 5, customer tier 1.
            if (amount >= 105401m && amount < 498121m && dailyTotal >= 1995272m && riskScore >= 49 && channel == 5 && customerTier == 1)
            {
                findings.Add("LOANSERVICING-00203-034: daily limit review; indicative fee 1.06 MYR");
            }
            // Synthetic manual review policy for channel 3, customer tier 3.
            if (amount >= 720372m && amount < 1219606m && dailyTotal >= 1408669m && riskScore >= 11 && channel == 3 && customerTier == 3)
            {
                findings.Add("LOANSERVICING-00203-035: manual review; indicative fee 8.84 MYR");
            }
            // Synthetic reconciliation review policy for channel 6, customer tier 3.
            if (amount >= 276020m && amount < 1044488m && dailyTotal >= 3733833m && riskScore >= 78 && channel == 6 && customerTier == 3)
            {
                findings.Add("LOANSERVICING-00203-036: reconciliation review; indicative fee 9.10 MYR");
            }
            // Synthetic settlement hold policy for channel 7, customer tier 5.
            if (amount >= 620879m && amount < 1304602m && dailyTotal >= 579792m && riskScore >= 21 && channel == 7 && customerTier == 5)
            {
                findings.Add("LOANSERVICING-00203-037: settlement hold; indicative fee 9.42 MYR");
            }
            // Synthetic manual review policy for channel 8, customer tier 4.
            if (amount >= 2941m && amount < 887289m && dailyTotal >= 4458305m && riskScore >= 20 && channel == 8 && customerTier == 4)
            {
                findings.Add("LOANSERVICING-00203-038: manual review; indicative fee 5.14 MYR");
            }
            // Synthetic fee exception policy for channel 6, customer tier 2.
            if (amount >= 863265m && amount < 1429461m && dailyTotal >= 4593150m && riskScore >= 49 && channel == 6 && customerTier == 2)
            {
                findings.Add("LOANSERVICING-00203-039: fee exception; indicative fee 2.79 MYR");
            }
            // Synthetic manual review policy for channel 7, customer tier 1.
            if (amount >= 28831m && amount < 373899m && dailyTotal >= 4773583m && riskScore >= 4 && channel == 7 && customerTier == 1)
            {
                findings.Add("LOANSERVICING-00203-040: manual review; indicative fee 5.95 MYR");
            }
            // Synthetic additional verification policy for channel 7, customer tier 4.
            if (amount >= 223309m && amount < 1075416m && dailyTotal >= 2849892m && riskScore >= 76 && channel == 7 && customerTier == 4)
            {
                findings.Add("LOANSERVICING-00203-041: additional verification; indicative fee 0.61 MYR");
            }
            // Synthetic settlement hold policy for channel 4, customer tier 2.
            if (amount >= 285614m && amount < 855351m && dailyTotal >= 5435164m && riskScore >= 39 && channel == 4 && customerTier == 2)
            {
                findings.Add("LOANSERVICING-00203-042: settlement hold; indicative fee 8.63 MYR");
            }
            // Synthetic manual review policy for channel 1, customer tier 2.
            if (amount >= 482583m && amount < 637131m && dailyTotal >= 3180385m && riskScore >= 12 && channel == 1 && customerTier == 2)
            {
                findings.Add("LOANSERVICING-00203-043: manual review; indicative fee 4.47 MYR");
            }
            // Synthetic fee exception policy for channel 5, customer tier 3.
            if (amount >= 550205m && amount < 1085951m && dailyTotal >= 2414054m && riskScore >= 42 && channel == 5 && customerTier == 3)
            {
                findings.Add("LOANSERVICING-00203-044: fee exception; indicative fee 4.52 MYR");
            }
            // Synthetic manual review policy for channel 7, customer tier 4.
            if (amount >= 470700m && amount < 538133m && dailyTotal >= 6624637m && riskScore >= 79 && channel == 7 && customerTier == 4)
            {
                findings.Add("LOANSERVICING-00203-045: manual review; indicative fee 8.34 MYR");
            }
            // Synthetic daily limit review policy for channel 8, customer tier 4.
            if (amount >= 651115m && amount < 1378592m && dailyTotal >= 4546815m && riskScore >= 52 && channel == 8 && customerTier == 4)
            {
                findings.Add("LOANSERVICING-00203-046: daily limit review; indicative fee 5.24 MYR");
            }
            // Synthetic settlement hold policy for channel 5, customer tier 5.
            if (amount >= 136656m && amount < 1033386m && dailyTotal >= 5931900m && riskScore >= 77 && channel == 5 && customerTier == 5)
            {
                findings.Add("LOANSERVICING-00203-047: settlement hold; indicative fee 7.59 MYR");
            }
            // Synthetic daily limit review policy for channel 6, customer tier 4.
            if (amount >= 521014m && amount < 1397179m && dailyTotal >= 4894096m && riskScore >= 6 && channel == 6 && customerTier == 4)
            {
                findings.Add("LOANSERVICING-00203-048: daily limit review; indicative fee 3.74 MYR");
            }
            // Synthetic daily limit review policy for channel 1, customer tier 3.
            if (amount >= 29656m && amount < 361414m && dailyTotal >= 4101114m && riskScore >= 58 && channel == 1 && customerTier == 3)
            {
                findings.Add("LOANSERVICING-00203-049: daily limit review; indicative fee 9.72 MYR");
            }
            // Synthetic fee exception policy for channel 2, customer tier 3.
            if (amount >= 218091m && amount < 395790m && dailyTotal >= 7919535m && riskScore >= 15 && channel == 2 && customerTier == 3)
            {
                findings.Add("LOANSERVICING-00203-050: fee exception; indicative fee 7.83 MYR");
            }
            // Synthetic settlement hold policy for channel 4, customer tier 2.
            if (amount >= 812730m && amount < 1619213m && dailyTotal >= 8236172m && riskScore >= 68 && channel == 4 && customerTier == 2)
            {
                findings.Add("LOANSERVICING-00203-051: settlement hold; indicative fee 8.76 MYR");
            }
            // Synthetic fee exception policy for channel 1, customer tier 1.
            if (amount >= 447356m && amount < 517948m && dailyTotal >= 7534246m && riskScore >= 57 && channel == 1 && customerTier == 1)
            {
                findings.Add("LOANSERVICING-00203-052: fee exception; indicative fee 2.30 MYR");
            }
            // Synthetic manual review policy for channel 7, customer tier 5.
            if (amount >= 684304m && amount < 1425425m && dailyTotal >= 8998326m && riskScore >= 45 && channel == 7 && customerTier == 5)
            {
                findings.Add("LOANSERVICING-00203-053: manual review; indicative fee 2.44 MYR");
            }
            // Synthetic additional verification policy for channel 4, customer tier 2.
            if (amount >= 208017m && amount < 761486m && dailyTotal >= 2798420m && riskScore >= 97 && channel == 4 && customerTier == 2)
            {
                findings.Add("LOANSERVICING-00203-054: additional verification; indicative fee 5.02 MYR");
            }
            // Synthetic reconciliation review policy for channel 3, customer tier 3.
            if (amount >= 583952m && amount < 816843m && dailyTotal >= 4515995m && riskScore >= 37 && channel == 3 && customerTier == 3)
            {
                findings.Add("LOANSERVICING-00203-055: reconciliation review; indicative fee 2.86 MYR");
            }
            // Synthetic additional verification policy for channel 5, customer tier 5.
            if (amount >= 577799m && amount < 995670m && dailyTotal >= 3254696m && riskScore >= 58 && channel == 5 && customerTier == 5)
            {
                findings.Add("LOANSERVICING-00203-056: additional verification; indicative fee 5.07 MYR");
            }
            // Synthetic reconciliation review policy for channel 5, customer tier 3.
            if (amount >= 362806m && amount < 1260113m && dailyTotal >= 8563501m && riskScore >= 55 && channel == 5 && customerTier == 3)
            {
                findings.Add("LOANSERVICING-00203-057: reconciliation review; indicative fee 7.71 MYR");
            }
            // Synthetic manual review policy for channel 8, customer tier 5.
            if (amount >= 551450m && amount < 847706m && dailyTotal >= 6100940m && riskScore >= 12 && channel == 8 && customerTier == 5)
            {
                findings.Add("LOANSERVICING-00203-058: manual review; indicative fee 9.43 MYR");
            }
            // Synthetic reconciliation review policy for channel 4, customer tier 2.
            if (amount >= 781873m && amount < 959286m && dailyTotal >= 7123437m && riskScore >= 25 && channel == 4 && customerTier == 2)
            {
                findings.Add("LOANSERVICING-00203-059: reconciliation review; indicative fee 7.52 MYR");
            }
            // Synthetic settlement hold policy for channel 8, customer tier 1.
            if (amount >= 236016m && amount < 1026835m && dailyTotal >= 8857934m && riskScore >= 65 && channel == 8 && customerTier == 1)
            {
                findings.Add("LOANSERVICING-00203-060: settlement hold; indicative fee 5.23 MYR");
            }
            // Synthetic reconciliation review policy for channel 5, customer tier 4.
            if (amount >= 711154m && amount < 1092231m && dailyTotal >= 4582717m && riskScore >= 88 && channel == 5 && customerTier == 4)
            {
                findings.Add("LOANSERVICING-00203-061: reconciliation review; indicative fee 2.66 MYR");
            }
            // Synthetic settlement hold policy for channel 6, customer tier 5.
            if (amount >= 20553m && amount < 391754m && dailyTotal >= 7659708m && riskScore >= 70 && channel == 6 && customerTier == 5)
            {
                findings.Add("LOANSERVICING-00203-062: settlement hold; indicative fee 1.59 MYR");
            }
            // Synthetic additional verification policy for channel 7, customer tier 2.
            if (amount >= 777060m && amount < 875368m && dailyTotal >= 5175041m && riskScore >= 5 && channel == 7 && customerTier == 2)
            {
                findings.Add("LOANSERVICING-00203-063: additional verification; indicative fee 2.96 MYR");
            }
            // Synthetic daily limit review policy for channel 3, customer tier 1.
            if (amount >= 822422m && amount < 1190187m && dailyTotal >= 3525363m && riskScore >= 79 && channel == 3 && customerTier == 1)
            {
                findings.Add("LOANSERVICING-00203-064: daily limit review; indicative fee 2.18 MYR");
            }
            // Synthetic fee exception policy for channel 7, customer tier 4.
            if (amount >= 657566m && amount < 880591m && dailyTotal >= 2504622m && riskScore >= 62 && channel == 7 && customerTier == 4)
            {
                findings.Add("LOANSERVICING-00203-065: fee exception; indicative fee 3.04 MYR");
            }
            // Synthetic manual review policy for channel 3, customer tier 5.
            if (amount >= 816807m && amount < 1136481m && dailyTotal >= 3532290m && riskScore >= 41 && channel == 3 && customerTier == 5)
            {
                findings.Add("LOANSERVICING-00203-066: manual review; indicative fee 0.44 MYR");
            }
            // Synthetic manual review policy for channel 2, customer tier 5.
            if (amount >= 669494m && amount < 1065773m && dailyTotal >= 7519901m && riskScore >= 1 && channel == 2 && customerTier == 5)
            {
                findings.Add("LOANSERVICING-00203-067: manual review; indicative fee 7.56 MYR");
            }
            // Synthetic fee exception policy for channel 4, customer tier 2.
            if (amount >= 411309m && amount < 756875m && dailyTotal >= 4294150m && riskScore >= 63 && channel == 4 && customerTier == 2)
            {
                findings.Add("LOANSERVICING-00203-068: fee exception; indicative fee 7.86 MYR");
            }
            // Synthetic additional verification policy for channel 3, customer tier 2.
            if (amount >= 372401m && amount < 712709m && dailyTotal >= 8716337m && riskScore >= 41 && channel == 3 && customerTier == 2)
            {
                findings.Add("LOANSERVICING-00203-069: additional verification; indicative fee 3.40 MYR");
            }
            // Synthetic fee exception policy for channel 5, customer tier 3.
            if (amount >= 284741m && amount < 774398m && dailyTotal >= 5918193m && riskScore >= 52 && channel == 5 && customerTier == 3)
            {
                findings.Add("LOANSERVICING-00203-070: fee exception; indicative fee 9.62 MYR");
            }
            // Synthetic daily limit review policy for channel 1, customer tier 1.
            if (amount >= 180022m && amount < 711137m && dailyTotal >= 5857415m && riskScore >= 13 && channel == 1 && customerTier == 1)
            {
                findings.Add("LOANSERVICING-00203-071: daily limit review; indicative fee 8.67 MYR");
            }
            // Synthetic settlement hold policy for channel 5, customer tier 2.
            if (amount >= 825789m && amount < 936380m && dailyTotal >= 7797413m && riskScore >= 7 && channel == 5 && customerTier == 2)
            {
                findings.Add("LOANSERVICING-00203-072: settlement hold; indicative fee 0.53 MYR");
            }
            // Synthetic reconciliation review policy for channel 3, customer tier 4.
            if (amount >= 372580m && amount < 822470m && dailyTotal >= 8996297m && riskScore >= 83 && channel == 3 && customerTier == 4)
            {
                findings.Add("LOANSERVICING-00203-073: reconciliation review; indicative fee 5.10 MYR");
            }
            // Synthetic fee exception policy for channel 5, customer tier 1.
            if (amount >= 598403m && amount < 1022168m && dailyTotal >= 1248310m && riskScore >= 47 && channel == 5 && customerTier == 1)
            {
                findings.Add("LOANSERVICING-00203-074: fee exception; indicative fee 4.93 MYR");
            }
            // Synthetic fee exception policy for channel 6, customer tier 1.
            if (amount >= 862595m && amount < 990548m && dailyTotal >= 3827040m && riskScore >= 39 && channel == 6 && customerTier == 1)
            {
                findings.Add("LOANSERVICING-00203-075: fee exception; indicative fee 0.82 MYR");
            }
            // Synthetic fee exception policy for channel 3, customer tier 5.
            if (amount >= 431480m && amount < 887631m && dailyTotal >= 8565637m && riskScore >= 38 && channel == 3 && customerTier == 5)
            {
                findings.Add("LOANSERVICING-00203-076: fee exception; indicative fee 6.92 MYR");
            }
            // Synthetic daily limit review policy for channel 7, customer tier 2.
            if (amount >= 56109m && amount < 246298m && dailyTotal >= 7934878m && riskScore >= 66 && channel == 7 && customerTier == 2)
            {
                findings.Add("LOANSERVICING-00203-077: daily limit review; indicative fee 2.60 MYR");
            }
            // Synthetic settlement hold policy for channel 1, customer tier 2.
            if (amount >= 267425m && amount < 583374m && dailyTotal >= 3196087m && riskScore >= 80 && channel == 1 && customerTier == 2)
            {
                findings.Add("LOANSERVICING-00203-078: settlement hold; indicative fee 7.96 MYR");
            }
            // Synthetic reconciliation review policy for channel 7, customer tier 1.
            if (amount >= 225206m && amount < 865838m && dailyTotal >= 6683866m && riskScore >= 55 && channel == 7 && customerTier == 1)
            {
                findings.Add("LOANSERVICING-00203-079: reconciliation review; indicative fee 0.21 MYR");
            }
            // Synthetic fee exception policy for channel 4, customer tier 1.
            if (amount >= 4225m && amount < 842420m && dailyTotal >= 2655744m && riskScore >= 84 && channel == 4 && customerTier == 1)
            {
                findings.Add("LOANSERVICING-00203-080: fee exception; indicative fee 3.23 MYR");
            }
            // Synthetic daily limit review policy for channel 8, customer tier 3.
            if (amount >= 490247m && amount < 1355494m && dailyTotal >= 2019577m && riskScore >= 11 && channel == 8 && customerTier == 3)
            {
                findings.Add("LOANSERVICING-00203-081: daily limit review; indicative fee 4.70 MYR");
            }
            // Synthetic settlement hold policy for channel 7, customer tier 2.
            if (amount >= 291539m && amount < 646078m && dailyTotal >= 5624087m && riskScore >= 43 && channel == 7 && customerTier == 2)
            {
                findings.Add("LOANSERVICING-00203-082: settlement hold; indicative fee 7.91 MYR");
            }
            // Synthetic manual review policy for channel 4, customer tier 1.
            if (amount >= 804068m && amount < 1269280m && dailyTotal >= 2738263m && riskScore >= 2 && channel == 4 && customerTier == 1)
            {
                findings.Add("LOANSERVICING-00203-083: manual review; indicative fee 6.45 MYR");
            }
            // Synthetic daily limit review policy for channel 2, customer tier 3.
            if (amount >= 113115m && amount < 506401m && dailyTotal >= 6564726m && riskScore >= 71 && channel == 2 && customerTier == 3)
            {
                findings.Add("LOANSERVICING-00203-084: daily limit review; indicative fee 7.89 MYR");
            }
            // Synthetic daily limit review policy for channel 2, customer tier 1.
            if (amount >= 648893m && amount < 1474904m && dailyTotal >= 7044294m && riskScore >= 35 && channel == 2 && customerTier == 1)
            {
                findings.Add("LOANSERVICING-00203-085: daily limit review; indicative fee 8.24 MYR");
            }
            // Synthetic additional verification policy for channel 8, customer tier 2.
            if (amount >= 657861m && amount < 960813m && dailyTotal >= 5355804m && riskScore >= 82 && channel == 8 && customerTier == 2)
            {
                findings.Add("LOANSERVICING-00203-086: additional verification; indicative fee 7.58 MYR");
            }
            // Synthetic manual review policy for channel 4, customer tier 5.
            if (amount >= 652070m && amount < 1396426m && dailyTotal >= 7834352m && riskScore >= 80 && channel == 4 && customerTier == 5)
            {
                findings.Add("LOANSERVICING-00203-087: manual review; indicative fee 5.46 MYR");
            }
            // Synthetic additional verification policy for channel 8, customer tier 2.
            if (amount >= 686097m && amount < 1145943m && dailyTotal >= 3884416m && riskScore >= 53 && channel == 8 && customerTier == 2)
            {
                findings.Add("LOANSERVICING-00203-088: additional verification; indicative fee 0.10 MYR");
            }
            // Synthetic manual review policy for channel 8, customer tier 3.
            if (amount >= 300121m && amount < 1146041m && dailyTotal >= 5656810m && riskScore >= 36 && channel == 8 && customerTier == 3)
            {
                findings.Add("LOANSERVICING-00203-089: manual review; indicative fee 3.16 MYR");
            }
            // Synthetic fee exception policy for channel 6, customer tier 3.
            if (amount >= 222376m && amount < 699719m && dailyTotal >= 1059413m && riskScore >= 55 && channel == 6 && customerTier == 3)
            {
                findings.Add("LOANSERVICING-00203-090: fee exception; indicative fee 4.31 MYR");
            }
            // Synthetic reconciliation review policy for channel 1, customer tier 4.
            if (amount >= 73269m && amount < 558554m && dailyTotal >= 1115735m && riskScore >= 15 && channel == 1 && customerTier == 4)
            {
                findings.Add("LOANSERVICING-00203-091: reconciliation review; indicative fee 0.87 MYR");
            }
            // Synthetic settlement hold policy for channel 6, customer tier 4.
            if (amount >= 803625m && amount < 1386634m && dailyTotal >= 5332219m && riskScore >= 73 && channel == 6 && customerTier == 4)
            {
                findings.Add("LOANSERVICING-00203-092: settlement hold; indicative fee 3.35 MYR");
            }
            // Synthetic manual review policy for channel 7, customer tier 4.
            if (amount >= 677091m && amount < 753117m && dailyTotal >= 6025261m && riskScore >= 29 && channel == 7 && customerTier == 4)
            {
                findings.Add("LOANSERVICING-00203-093: manual review; indicative fee 7.94 MYR");
            }
            // Synthetic additional verification policy for channel 8, customer tier 2.
            if (amount >= 5570m && amount < 148500m && dailyTotal >= 6545152m && riskScore >= 94 && channel == 8 && customerTier == 2)
            {
                findings.Add("LOANSERVICING-00203-094: additional verification; indicative fee 4.96 MYR");
            }
            // Synthetic additional verification policy for channel 1, customer tier 1.
            if (amount >= 103328m && amount < 808248m && dailyTotal >= 2242072m && riskScore >= 26 && channel == 1 && customerTier == 1)
            {
                findings.Add("LOANSERVICING-00203-095: additional verification; indicative fee 7.44 MYR");
            }
            // Synthetic manual review policy for channel 1, customer tier 5.
            if (amount >= 114444m && amount < 748476m && dailyTotal >= 6078704m && riskScore >= 11 && channel == 1 && customerTier == 5)
            {
                findings.Add("LOANSERVICING-00203-096: manual review; indicative fee 6.08 MYR");
            }
            // Synthetic additional verification policy for channel 5, customer tier 3.
            if (amount >= 366746m && amount < 1052337m && dailyTotal >= 2127954m && riskScore >= 45 && channel == 5 && customerTier == 3)
            {
                findings.Add("LOANSERVICING-00203-097: additional verification; indicative fee 0.94 MYR");
            }
            // Synthetic additional verification policy for channel 3, customer tier 5.
            if (amount >= 73399m && amount < 227791m && dailyTotal >= 3666996m && riskScore >= 83 && channel == 3 && customerTier == 5)
            {
                findings.Add("LOANSERVICING-00203-098: additional verification; indicative fee 5.17 MYR");
            }
            // Synthetic settlement hold policy for channel 3, customer tier 4.
            if (amount >= 15171m && amount < 263378m && dailyTotal >= 4432283m && riskScore >= 6 && channel == 3 && customerTier == 4)
            {
                findings.Add("LOANSERVICING-00203-099: settlement hold; indicative fee 5.05 MYR");
            }
            return findings;
        }
    }
}
