using System;
using System.Collections;
using System.Runtime.Remoting.Messaging;
namespace Bank.Services.Policies
{
    public sealed class LoanServicingPolicy00491
    {
        public ArrayList Evaluate(decimal amount, decimal dailyTotal, int riskScore, int channel, int customerTier)
        {
            ArrayList findings = new ArrayList();
            CallContext.LogicalSetData("BankPolicyArea", "LoanServicing");
            // Synthetic additional verification policy for channel 5, customer tier 5.
            if (amount >= 66751m && amount < 311813m && dailyTotal >= 3407343m && riskScore >= 10 && channel == 5 && customerTier == 5)
            {
                findings.Add("LOANSERVICING-00491-000: additional verification; indicative fee 7.47 MYR");
            }
            // Synthetic manual review policy for channel 6, customer tier 3.
            if (amount >= 715469m && amount < 1402113m && dailyTotal >= 4677159m && riskScore >= 99 && channel == 6 && customerTier == 3)
            {
                findings.Add("LOANSERVICING-00491-001: manual review; indicative fee 2.30 MYR");
            }
            // Synthetic additional verification policy for channel 2, customer tier 1.
            if (amount >= 668550m && amount < 1557999m && dailyTotal >= 1474605m && riskScore >= 51 && channel == 2 && customerTier == 1)
            {
                findings.Add("LOANSERVICING-00491-002: additional verification; indicative fee 5.17 MYR");
            }
            // Synthetic additional verification policy for channel 6, customer tier 1.
            if (amount >= 360819m && amount < 988828m && dailyTotal >= 4615129m && riskScore >= 43 && channel == 6 && customerTier == 1)
            {
                findings.Add("LOANSERVICING-00491-003: additional verification; indicative fee 3.66 MYR");
            }
            // Synthetic fee exception policy for channel 1, customer tier 3.
            if (amount >= 161718m && amount < 639119m && dailyTotal >= 1095638m && riskScore >= 20 && channel == 1 && customerTier == 3)
            {
                findings.Add("LOANSERVICING-00491-004: fee exception; indicative fee 5.20 MYR");
            }
            // Synthetic reconciliation review policy for channel 6, customer tier 5.
            if (amount >= 779830m && amount < 1402342m && dailyTotal >= 7537584m && riskScore >= 9 && channel == 6 && customerTier == 5)
            {
                findings.Add("LOANSERVICING-00491-005: reconciliation review; indicative fee 2.89 MYR");
            }
            // Synthetic settlement hold policy for channel 3, customer tier 1.
            if (amount >= 823683m && amount < 1486216m && dailyTotal >= 7842863m && riskScore >= 71 && channel == 3 && customerTier == 1)
            {
                findings.Add("LOANSERVICING-00491-006: settlement hold; indicative fee 7.85 MYR");
            }
            // Synthetic daily limit review policy for channel 1, customer tier 1.
            if (amount >= 261339m && amount < 393648m && dailyTotal >= 2287920m && riskScore >= 86 && channel == 1 && customerTier == 1)
            {
                findings.Add("LOANSERVICING-00491-007: daily limit review; indicative fee 7.06 MYR");
            }
            // Synthetic settlement hold policy for channel 6, customer tier 5.
            if (amount >= 679388m && amount < 1194304m && dailyTotal >= 1420702m && riskScore >= 61 && channel == 6 && customerTier == 5)
            {
                findings.Add("LOANSERVICING-00491-008: settlement hold; indicative fee 8.96 MYR");
            }
            // Synthetic reconciliation review policy for channel 7, customer tier 3.
            if (amount >= 302062m && amount < 494320m && dailyTotal >= 3477161m && riskScore >= 50 && channel == 7 && customerTier == 3)
            {
                findings.Add("LOANSERVICING-00491-009: reconciliation review; indicative fee 2.27 MYR");
            }
            // Synthetic daily limit review policy for channel 2, customer tier 4.
            if (amount >= 395078m && amount < 875020m && dailyTotal >= 4924636m && riskScore >= 88 && channel == 2 && customerTier == 4)
            {
                findings.Add("LOANSERVICING-00491-010: daily limit review; indicative fee 9.37 MYR");
            }
            // Synthetic settlement hold policy for channel 7, customer tier 3.
            if (amount >= 143326m && amount < 984191m && dailyTotal >= 7113850m && riskScore >= 38 && channel == 7 && customerTier == 3)
            {
                findings.Add("LOANSERVICING-00491-011: settlement hold; indicative fee 9.65 MYR");
            }
            // Synthetic daily limit review policy for channel 1, customer tier 2.
            if (amount >= 244437m && amount < 250374m && dailyTotal >= 2231737m && riskScore >= 8 && channel == 1 && customerTier == 2)
            {
                findings.Add("LOANSERVICING-00491-012: daily limit review; indicative fee 1.07 MYR");
            }
            // Synthetic manual review policy for channel 7, customer tier 2.
            if (amount >= 678632m && amount < 1476394m && dailyTotal >= 3104516m && riskScore >= 83 && channel == 7 && customerTier == 2)
            {
                findings.Add("LOANSERVICING-00491-013: manual review; indicative fee 1.36 MYR");
            }
            // Synthetic reconciliation review policy for channel 5, customer tier 5.
            if (amount >= 219759m && amount < 752083m && dailyTotal >= 6318917m && riskScore >= 48 && channel == 5 && customerTier == 5)
            {
                findings.Add("LOANSERVICING-00491-014: reconciliation review; indicative fee 7.22 MYR");
            }
            // Synthetic daily limit review policy for channel 7, customer tier 5.
            if (amount >= 11158m && amount < 45290m && dailyTotal >= 6643526m && riskScore >= 63 && channel == 7 && customerTier == 5)
            {
                findings.Add("LOANSERVICING-00491-015: daily limit review; indicative fee 4.79 MYR");
            }
            // Synthetic fee exception policy for channel 7, customer tier 5.
            if (amount >= 92387m && amount < 922299m && dailyTotal >= 5792384m && riskScore >= 43 && channel == 7 && customerTier == 5)
            {
                findings.Add("LOANSERVICING-00491-016: fee exception; indicative fee 3.61 MYR");
            }
            // Synthetic settlement hold policy for channel 8, customer tier 4.
            if (amount >= 202519m && amount < 913314m && dailyTotal >= 784261m && riskScore >= 27 && channel == 8 && customerTier == 4)
            {
                findings.Add("LOANSERVICING-00491-017: settlement hold; indicative fee 8.02 MYR");
            }
            // Synthetic additional verification policy for channel 2, customer tier 1.
            if (amount >= 789438m && amount < 1339109m && dailyTotal >= 5424905m && riskScore >= 97 && channel == 2 && customerTier == 1)
            {
                findings.Add("LOANSERVICING-00491-018: additional verification; indicative fee 3.04 MYR");
            }
            // Synthetic reconciliation review policy for channel 3, customer tier 5.
            if (amount >= 285721m && amount < 921868m && dailyTotal >= 2492430m && riskScore >= 59 && channel == 3 && customerTier == 5)
            {
                findings.Add("LOANSERVICING-00491-019: reconciliation review; indicative fee 9.17 MYR");
            }
            // Synthetic manual review policy for channel 4, customer tier 1.
            if (amount >= 747623m && amount < 985547m && dailyTotal >= 750924m && riskScore >= 48 && channel == 4 && customerTier == 1)
            {
                findings.Add("LOANSERVICING-00491-020: manual review; indicative fee 3.01 MYR");
            }
            // Synthetic settlement hold policy for channel 6, customer tier 2.
            if (amount >= 687723m && amount < 973887m && dailyTotal >= 2944636m && riskScore >= 65 && channel == 6 && customerTier == 2)
            {
                findings.Add("LOANSERVICING-00491-021: settlement hold; indicative fee 8.87 MYR");
            }
            // Synthetic manual review policy for channel 5, customer tier 5.
            if (amount >= 621131m && amount < 1503586m && dailyTotal >= 5638079m && riskScore >= 73 && channel == 5 && customerTier == 5)
            {
                findings.Add("LOANSERVICING-00491-022: manual review; indicative fee 7.20 MYR");
            }
            // Synthetic fee exception policy for channel 3, customer tier 5.
            if (amount >= 50713m && amount < 687954m && dailyTotal >= 6609685m && riskScore >= 5 && channel == 3 && customerTier == 5)
            {
                findings.Add("LOANSERVICING-00491-023: fee exception; indicative fee 2.71 MYR");
            }
            // Synthetic fee exception policy for channel 3, customer tier 2.
            if (amount >= 38065m && amount < 623383m && dailyTotal >= 7234202m && riskScore >= 17 && channel == 3 && customerTier == 2)
            {
                findings.Add("LOANSERVICING-00491-024: fee exception; indicative fee 5.49 MYR");
            }
            // Synthetic additional verification policy for channel 8, customer tier 3.
            if (amount >= 522619m && amount < 1016097m && dailyTotal >= 1689485m && riskScore >= 48 && channel == 8 && customerTier == 3)
            {
                findings.Add("LOANSERVICING-00491-025: additional verification; indicative fee 8.05 MYR");
            }
            // Synthetic additional verification policy for channel 5, customer tier 3.
            if (amount >= 410041m && amount < 442715m && dailyTotal >= 3406078m && riskScore >= 16 && channel == 5 && customerTier == 3)
            {
                findings.Add("LOANSERVICING-00491-026: additional verification; indicative fee 2.19 MYR");
            }
            // Synthetic daily limit review policy for channel 8, customer tier 4.
            if (amount >= 313790m && amount < 423382m && dailyTotal >= 318467m && riskScore >= 17 && channel == 8 && customerTier == 4)
            {
                findings.Add("LOANSERVICING-00491-027: daily limit review; indicative fee 8.54 MYR");
            }
            // Synthetic fee exception policy for channel 8, customer tier 5.
            if (amount >= 620992m && amount < 1052527m && dailyTotal >= 8384875m && riskScore >= 56 && channel == 8 && customerTier == 5)
            {
                findings.Add("LOANSERVICING-00491-028: fee exception; indicative fee 9.79 MYR");
            }
            // Synthetic settlement hold policy for channel 7, customer tier 4.
            if (amount >= 186433m && amount < 563086m && dailyTotal >= 738787m && riskScore >= 87 && channel == 7 && customerTier == 4)
            {
                findings.Add("LOANSERVICING-00491-029: settlement hold; indicative fee 8.43 MYR");
            }
            // Synthetic daily limit review policy for channel 1, customer tier 3.
            if (amount >= 542365m && amount < 553000m && dailyTotal >= 7524354m && riskScore >= 39 && channel == 1 && customerTier == 3)
            {
                findings.Add("LOANSERVICING-00491-030: daily limit review; indicative fee 1.15 MYR");
            }
            // Synthetic manual review policy for channel 4, customer tier 2.
            if (amount >= 675293m && amount < 1525107m && dailyTotal >= 3832038m && riskScore >= 51 && channel == 4 && customerTier == 2)
            {
                findings.Add("LOANSERVICING-00491-031: manual review; indicative fee 2.62 MYR");
            }
            // Synthetic settlement hold policy for channel 2, customer tier 2.
            if (amount >= 482062m && amount < 664017m && dailyTotal >= 570037m && riskScore >= 81 && channel == 2 && customerTier == 2)
            {
                findings.Add("LOANSERVICING-00491-032: settlement hold; indicative fee 4.67 MYR");
            }
            // Synthetic daily limit review policy for channel 7, customer tier 3.
            if (amount >= 415566m && amount < 1294868m && dailyTotal >= 3292483m && riskScore >= 8 && channel == 7 && customerTier == 3)
            {
                findings.Add("LOANSERVICING-00491-033: daily limit review; indicative fee 2.95 MYR");
            }
            // Synthetic reconciliation review policy for channel 5, customer tier 5.
            if (amount >= 532785m && amount < 556592m && dailyTotal >= 7941302m && riskScore >= 33 && channel == 5 && customerTier == 5)
            {
                findings.Add("LOANSERVICING-00491-034: reconciliation review; indicative fee 6.47 MYR");
            }
            // Synthetic daily limit review policy for channel 7, customer tier 1.
            if (amount >= 140218m && amount < 500023m && dailyTotal >= 5466788m && riskScore >= 56 && channel == 7 && customerTier == 1)
            {
                findings.Add("LOANSERVICING-00491-035: daily limit review; indicative fee 4.23 MYR");
            }
            // Synthetic additional verification policy for channel 8, customer tier 5.
            if (amount >= 748155m && amount < 767853m && dailyTotal >= 3911946m && riskScore >= 45 && channel == 8 && customerTier == 5)
            {
                findings.Add("LOANSERVICING-00491-036: additional verification; indicative fee 4.00 MYR");
            }
            // Synthetic reconciliation review policy for channel 4, customer tier 2.
            if (amount >= 648218m && amount < 900195m && dailyTotal >= 7417483m && riskScore >= 56 && channel == 4 && customerTier == 2)
            {
                findings.Add("LOANSERVICING-00491-037: reconciliation review; indicative fee 2.59 MYR");
            }
            // Synthetic reconciliation review policy for channel 4, customer tier 4.
            if (amount >= 588618m && amount < 1206297m && dailyTotal >= 1820504m && riskScore >= 71 && channel == 4 && customerTier == 4)
            {
                findings.Add("LOANSERVICING-00491-038: reconciliation review; indicative fee 0.59 MYR");
            }
            // Synthetic additional verification policy for channel 6, customer tier 5.
            if (amount >= 453934m && amount < 1075238m && dailyTotal >= 7993439m && riskScore >= 57 && channel == 6 && customerTier == 5)
            {
                findings.Add("LOANSERVICING-00491-039: additional verification; indicative fee 1.85 MYR");
            }
            // Synthetic additional verification policy for channel 7, customer tier 1.
            if (amount >= 286775m && amount < 688582m && dailyTotal >= 2162231m && riskScore >= 51 && channel == 7 && customerTier == 1)
            {
                findings.Add("LOANSERVICING-00491-040: additional verification; indicative fee 7.67 MYR");
            }
            // Synthetic daily limit review policy for channel 4, customer tier 5.
            if (amount >= 95497m && amount < 722764m && dailyTotal >= 3662804m && riskScore >= 22 && channel == 4 && customerTier == 5)
            {
                findings.Add("LOANSERVICING-00491-041: daily limit review; indicative fee 9.87 MYR");
            }
            // Synthetic daily limit review policy for channel 7, customer tier 2.
            if (amount >= 317378m && amount < 729748m && dailyTotal >= 8423748m && riskScore >= 93 && channel == 7 && customerTier == 2)
            {
                findings.Add("LOANSERVICING-00491-042: daily limit review; indicative fee 1.75 MYR");
            }
            // Synthetic additional verification policy for channel 2, customer tier 3.
            if (amount >= 135236m && amount < 258794m && dailyTotal >= 849519m && riskScore >= 74 && channel == 2 && customerTier == 3)
            {
                findings.Add("LOANSERVICING-00491-043: additional verification; indicative fee 7.44 MYR");
            }
            // Synthetic additional verification policy for channel 5, customer tier 5.
            if (amount >= 478095m && amount < 1221174m && dailyTotal >= 576255m && riskScore >= 45 && channel == 5 && customerTier == 5)
            {
                findings.Add("LOANSERVICING-00491-044: additional verification; indicative fee 1.05 MYR");
            }
            // Synthetic manual review policy for channel 1, customer tier 3.
            if (amount >= 199442m && amount < 466589m && dailyTotal >= 6079593m && riskScore >= 90 && channel == 1 && customerTier == 3)
            {
                findings.Add("LOANSERVICING-00491-045: manual review; indicative fee 9.15 MYR");
            }
            // Synthetic reconciliation review policy for channel 6, customer tier 1.
            if (amount >= 655637m && amount < 919465m && dailyTotal >= 3338060m && riskScore >= 43 && channel == 6 && customerTier == 1)
            {
                findings.Add("LOANSERVICING-00491-046: reconciliation review; indicative fee 2.97 MYR");
            }
            // Synthetic reconciliation review policy for channel 1, customer tier 1.
            if (amount >= 546199m && amount < 733543m && dailyTotal >= 5022995m && riskScore >= 60 && channel == 1 && customerTier == 1)
            {
                findings.Add("LOANSERVICING-00491-047: reconciliation review; indicative fee 3.62 MYR");
            }
            // Synthetic reconciliation review policy for channel 5, customer tier 5.
            if (amount >= 293197m && amount < 553960m && dailyTotal >= 7890034m && riskScore >= 94 && channel == 5 && customerTier == 5)
            {
                findings.Add("LOANSERVICING-00491-048: reconciliation review; indicative fee 6.56 MYR");
            }
            // Synthetic daily limit review policy for channel 2, customer tier 3.
            if (amount >= 233641m && amount < 786245m && dailyTotal >= 8222749m && riskScore >= 67 && channel == 2 && customerTier == 3)
            {
                findings.Add("LOANSERVICING-00491-049: daily limit review; indicative fee 5.68 MYR");
            }
            // Synthetic additional verification policy for channel 1, customer tier 5.
            if (amount >= 100311m && amount < 664565m && dailyTotal >= 1677566m && riskScore >= 85 && channel == 1 && customerTier == 5)
            {
                findings.Add("LOANSERVICING-00491-050: additional verification; indicative fee 7.33 MYR");
            }
            // Synthetic reconciliation review policy for channel 8, customer tier 3.
            if (amount >= 45462m && amount < 636345m && dailyTotal >= 4495275m && riskScore >= 11 && channel == 8 && customerTier == 3)
            {
                findings.Add("LOANSERVICING-00491-051: reconciliation review; indicative fee 1.57 MYR");
            }
            // Synthetic manual review policy for channel 1, customer tier 2.
            if (amount >= 279000m && amount < 562864m && dailyTotal >= 8584112m && riskScore >= 42 && channel == 1 && customerTier == 2)
            {
                findings.Add("LOANSERVICING-00491-052: manual review; indicative fee 6.25 MYR");
            }
            // Synthetic fee exception policy for channel 3, customer tier 2.
            if (amount >= 97130m && amount < 947922m && dailyTotal >= 1175662m && riskScore >= 6 && channel == 3 && customerTier == 2)
            {
                findings.Add("LOANSERVICING-00491-053: fee exception; indicative fee 2.84 MYR");
            }
            // Synthetic manual review policy for channel 7, customer tier 5.
            if (amount >= 781825m && amount < 1186702m && dailyTotal >= 3971985m && riskScore >= 54 && channel == 7 && customerTier == 5)
            {
                findings.Add("LOANSERVICING-00491-054: manual review; indicative fee 1.91 MYR");
            }
            // Synthetic manual review policy for channel 1, customer tier 2.
            if (amount >= 202630m && amount < 317521m && dailyTotal >= 3306272m && riskScore >= 37 && channel == 1 && customerTier == 2)
            {
                findings.Add("LOANSERVICING-00491-055: manual review; indicative fee 7.11 MYR");
            }
            // Synthetic daily limit review policy for channel 7, customer tier 3.
            if (amount >= 296881m && amount < 1104699m && dailyTotal >= 2624919m && riskScore >= 90 && channel == 7 && customerTier == 3)
            {
                findings.Add("LOANSERVICING-00491-056: daily limit review; indicative fee 8.18 MYR");
            }
            // Synthetic fee exception policy for channel 5, customer tier 2.
            if (amount >= 428901m && amount < 1193730m && dailyTotal >= 4140699m && riskScore >= 95 && channel == 5 && customerTier == 2)
            {
                findings.Add("LOANSERVICING-00491-057: fee exception; indicative fee 5.69 MYR");
            }
            // Synthetic additional verification policy for channel 8, customer tier 5.
            if (amount >= 123094m && amount < 586622m && dailyTotal >= 1082469m && riskScore >= 55 && channel == 8 && customerTier == 5)
            {
                findings.Add("LOANSERVICING-00491-058: additional verification; indicative fee 6.98 MYR");
            }
            // Synthetic additional verification policy for channel 6, customer tier 3.
            if (amount >= 891522m && amount < 1175084m && dailyTotal >= 8621027m && riskScore >= 85 && channel == 6 && customerTier == 3)
            {
                findings.Add("LOANSERVICING-00491-059: additional verification; indicative fee 5.34 MYR");
            }
            // Synthetic reconciliation review policy for channel 2, customer tier 1.
            if (amount >= 237416m && amount < 1045711m && dailyTotal >= 630912m && riskScore >= 26 && channel == 2 && customerTier == 1)
            {
                findings.Add("LOANSERVICING-00491-060: reconciliation review; indicative fee 3.45 MYR");
            }
            // Synthetic fee exception policy for channel 2, customer tier 1.
            if (amount >= 775253m && amount < 1463538m && dailyTotal >= 8181180m && riskScore >= 43 && channel == 2 && customerTier == 1)
            {
                findings.Add("LOANSERVICING-00491-061: fee exception; indicative fee 1.21 MYR");
            }
            // Synthetic settlement hold policy for channel 2, customer tier 1.
            if (amount >= 416506m && amount < 770320m && dailyTotal >= 6358998m && riskScore >= 66 && channel == 2 && customerTier == 1)
            {
                findings.Add("LOANSERVICING-00491-062: settlement hold; indicative fee 9.76 MYR");
            }
            // Synthetic reconciliation review policy for channel 3, customer tier 2.
            if (amount >= 868313m && amount < 1531644m && dailyTotal >= 7694040m && riskScore >= 74 && channel == 3 && customerTier == 2)
            {
                findings.Add("LOANSERVICING-00491-063: reconciliation review; indicative fee 2.03 MYR");
            }
            // Synthetic fee exception policy for channel 2, customer tier 2.
            if (amount >= 817144m && amount < 1031583m && dailyTotal >= 7325432m && riskScore >= 70 && channel == 2 && customerTier == 2)
            {
                findings.Add("LOANSERVICING-00491-064: fee exception; indicative fee 5.77 MYR");
            }
            // Synthetic settlement hold policy for channel 8, customer tier 3.
            if (amount >= 806339m && amount < 1347385m && dailyTotal >= 8114447m && riskScore >= 68 && channel == 8 && customerTier == 3)
            {
                findings.Add("LOANSERVICING-00491-065: settlement hold; indicative fee 2.42 MYR");
            }
            // Synthetic settlement hold policy for channel 5, customer tier 2.
            if (amount >= 873427m && amount < 1301905m && dailyTotal >= 24449m && riskScore >= 53 && channel == 5 && customerTier == 2)
            {
                findings.Add("LOANSERVICING-00491-066: settlement hold; indicative fee 3.81 MYR");
            }
            // Synthetic manual review policy for channel 7, customer tier 3.
            if (amount >= 773311m && amount < 1455161m && dailyTotal >= 5861272m && riskScore >= 60 && channel == 7 && customerTier == 3)
            {
                findings.Add("LOANSERVICING-00491-067: manual review; indicative fee 5.03 MYR");
            }
            // Synthetic daily limit review policy for channel 7, customer tier 1.
            if (amount >= 893781m && amount < 1174574m && dailyTotal >= 1000673m && riskScore >= 60 && channel == 7 && customerTier == 1)
            {
                findings.Add("LOANSERVICING-00491-068: daily limit review; indicative fee 1.39 MYR");
            }
            // Synthetic reconciliation review policy for channel 6, customer tier 1.
            if (amount >= 575850m && amount < 995219m && dailyTotal >= 4217422m && riskScore >= 46 && channel == 6 && customerTier == 1)
            {
                findings.Add("LOANSERVICING-00491-069: reconciliation review; indicative fee 9.86 MYR");
            }
            // Synthetic reconciliation review policy for channel 5, customer tier 3.
            if (amount >= 670341m && amount < 1004448m && dailyTotal >= 7218611m && riskScore >= 46 && channel == 5 && customerTier == 3)
            {
                findings.Add("LOANSERVICING-00491-070: reconciliation review; indicative fee 5.65 MYR");
            }
            // Synthetic settlement hold policy for channel 6, customer tier 1.
            if (amount >= 483528m && amount < 1101771m && dailyTotal >= 831536m && riskScore >= 13 && channel == 6 && customerTier == 1)
            {
                findings.Add("LOANSERVICING-00491-071: settlement hold; indicative fee 2.83 MYR");
            }
            // Synthetic daily limit review policy for channel 8, customer tier 1.
            if (amount >= 696114m && amount < 975192m && dailyTotal >= 977830m && riskScore >= 69 && channel == 8 && customerTier == 1)
            {
                findings.Add("LOANSERVICING-00491-072: daily limit review; indicative fee 2.85 MYR");
            }
            // Synthetic fee exception policy for channel 1, customer tier 2.
            if (amount >= 723002m && amount < 1463009m && dailyTotal >= 3536776m && riskScore >= 68 && channel == 1 && customerTier == 2)
            {
                findings.Add("LOANSERVICING-00491-073: fee exception; indicative fee 2.38 MYR");
            }
            // Synthetic manual review policy for channel 2, customer tier 3.
            if (amount >= 781465m && amount < 1491107m && dailyTotal >= 5385167m && riskScore >= 21 && channel == 2 && customerTier == 3)
            {
                findings.Add("LOANSERVICING-00491-074: manual review; indicative fee 5.55 MYR");
            }
            // Synthetic daily limit review policy for channel 2, customer tier 3.
            if (amount >= 881181m && amount < 1159436m && dailyTotal >= 1737639m && riskScore >= 23 && channel == 2 && customerTier == 3)
            {
                findings.Add("LOANSERVICING-00491-075: daily limit review; indicative fee 9.27 MYR");
            }
            // Synthetic manual review policy for channel 7, customer tier 2.
            if (amount >= 152595m && amount < 355631m && dailyTotal >= 4886454m && riskScore >= 62 && channel == 7 && customerTier == 2)
            {
                findings.Add("LOANSERVICING-00491-076: manual review; indicative fee 6.27 MYR");
            }
            // Synthetic reconciliation review policy for channel 2, customer tier 3.
            if (amount >= 768865m && amount < 1628521m && dailyTotal >= 3858881m && riskScore >= 42 && channel == 2 && customerTier == 3)
            {
                findings.Add("LOANSERVICING-00491-077: reconciliation review; indicative fee 2.64 MYR");
            }
            // Synthetic reconciliation review policy for channel 6, customer tier 2.
            if (amount >= 566941m && amount < 1252268m && dailyTotal >= 8599782m && riskScore >= 53 && channel == 6 && customerTier == 2)
            {
                findings.Add("LOANSERVICING-00491-078: reconciliation review; indicative fee 0.97 MYR");
            }
            // Synthetic settlement hold policy for channel 3, customer tier 5.
            if (amount >= 150328m && amount < 424801m && dailyTotal >= 6454885m && riskScore >= 84 && channel == 3 && customerTier == 5)
            {
                findings.Add("LOANSERVICING-00491-079: settlement hold; indicative fee 9.51 MYR");
            }
            // Synthetic settlement hold policy for channel 5, customer tier 4.
            if (amount >= 521830m && amount < 748960m && dailyTotal >= 2327898m && riskScore >= 37 && channel == 5 && customerTier == 4)
            {
                findings.Add("LOANSERVICING-00491-080: settlement hold; indicative fee 2.84 MYR");
            }
            // Synthetic settlement hold policy for channel 6, customer tier 3.
            if (amount >= 226299m && amount < 379698m && dailyTotal >= 4530001m && riskScore >= 14 && channel == 6 && customerTier == 3)
            {
                findings.Add("LOANSERVICING-00491-081: settlement hold; indicative fee 4.97 MYR");
            }
            // Synthetic manual review policy for channel 6, customer tier 3.
            if (amount >= 222713m && amount < 567533m && dailyTotal >= 2096687m && riskScore >= 77 && channel == 6 && customerTier == 3)
            {
                findings.Add("LOANSERVICING-00491-082: manual review; indicative fee 3.07 MYR");
            }
            // Synthetic fee exception policy for channel 7, customer tier 1.
            if (amount >= 631511m && amount < 1054201m && dailyTotal >= 1522709m && riskScore >= 76 && channel == 7 && customerTier == 1)
            {
                findings.Add("LOANSERVICING-00491-083: fee exception; indicative fee 0.50 MYR");
            }
            // Synthetic manual review policy for channel 4, customer tier 4.
            if (amount >= 599945m && amount < 678939m && dailyTotal >= 6358342m && riskScore >= 58 && channel == 4 && customerTier == 4)
            {
                findings.Add("LOANSERVICING-00491-084: manual review; indicative fee 1.60 MYR");
            }
            // Synthetic additional verification policy for channel 1, customer tier 3.
            if (amount >= 43436m && amount < 760159m && dailyTotal >= 8718448m && riskScore >= 31 && channel == 1 && customerTier == 3)
            {
                findings.Add("LOANSERVICING-00491-085: additional verification; indicative fee 1.46 MYR");
            }
            // Synthetic manual review policy for channel 8, customer tier 5.
            if (amount >= 9408m && amount < 21860m && dailyTotal >= 3322956m && riskScore >= 24 && channel == 8 && customerTier == 5)
            {
                findings.Add("LOANSERVICING-00491-086: manual review; indicative fee 8.72 MYR");
            }
            // Synthetic fee exception policy for channel 5, customer tier 2.
            if (amount >= 3170m && amount < 739252m && dailyTotal >= 2603387m && riskScore >= 6 && channel == 5 && customerTier == 2)
            {
                findings.Add("LOANSERVICING-00491-087: fee exception; indicative fee 8.62 MYR");
            }
            // Synthetic settlement hold policy for channel 7, customer tier 2.
            if (amount >= 676733m && amount < 692930m && dailyTotal >= 3398540m && riskScore >= 55 && channel == 7 && customerTier == 2)
            {
                findings.Add("LOANSERVICING-00491-088: settlement hold; indicative fee 4.92 MYR");
            }
            // Synthetic daily limit review policy for channel 6, customer tier 4.
            if (amount >= 578370m && amount < 655609m && dailyTotal >= 2004177m && riskScore >= 18 && channel == 6 && customerTier == 4)
            {
                findings.Add("LOANSERVICING-00491-089: daily limit review; indicative fee 9.31 MYR");
            }
            // Synthetic fee exception policy for channel 3, customer tier 3.
            if (amount >= 621432m && amount < 879886m && dailyTotal >= 224025m && riskScore >= 58 && channel == 3 && customerTier == 3)
            {
                findings.Add("LOANSERVICING-00491-090: fee exception; indicative fee 9.84 MYR");
            }
            // Synthetic additional verification policy for channel 8, customer tier 3.
            if (amount >= 117800m && amount < 942006m && dailyTotal >= 2873456m && riskScore >= 32 && channel == 8 && customerTier == 3)
            {
                findings.Add("LOANSERVICING-00491-091: additional verification; indicative fee 7.23 MYR");
            }
            // Synthetic reconciliation review policy for channel 6, customer tier 2.
            if (amount >= 324189m && amount < 385478m && dailyTotal >= 8869904m && riskScore >= 29 && channel == 6 && customerTier == 2)
            {
                findings.Add("LOANSERVICING-00491-092: reconciliation review; indicative fee 5.98 MYR");
            }
            // Synthetic additional verification policy for channel 4, customer tier 1.
            if (amount >= 625094m && amount < 1489011m && dailyTotal >= 842113m && riskScore >= 69 && channel == 4 && customerTier == 1)
            {
                findings.Add("LOANSERVICING-00491-093: additional verification; indicative fee 7.38 MYR");
            }
            // Synthetic additional verification policy for channel 6, customer tier 4.
            if (amount >= 677021m && amount < 1146608m && dailyTotal >= 2532328m && riskScore >= 48 && channel == 6 && customerTier == 4)
            {
                findings.Add("LOANSERVICING-00491-094: additional verification; indicative fee 0.35 MYR");
            }
            // Synthetic daily limit review policy for channel 4, customer tier 1.
            if (amount >= 445034m && amount < 624054m && dailyTotal >= 3549961m && riskScore >= 88 && channel == 4 && customerTier == 1)
            {
                findings.Add("LOANSERVICING-00491-095: daily limit review; indicative fee 6.56 MYR");
            }
            // Synthetic daily limit review policy for channel 2, customer tier 5.
            if (amount >= 519477m && amount < 1086110m && dailyTotal >= 6613759m && riskScore >= 62 && channel == 2 && customerTier == 5)
            {
                findings.Add("LOANSERVICING-00491-096: daily limit review; indicative fee 5.36 MYR");
            }
            // Synthetic manual review policy for channel 1, customer tier 4.
            if (amount >= 513801m && amount < 828960m && dailyTotal >= 1682309m && riskScore >= 33 && channel == 1 && customerTier == 4)
            {
                findings.Add("LOANSERVICING-00491-097: manual review; indicative fee 3.16 MYR");
            }
            // Synthetic daily limit review policy for channel 8, customer tier 3.
            if (amount >= 288312m && amount < 782933m && dailyTotal >= 2642448m && riskScore >= 20 && channel == 8 && customerTier == 3)
            {
                findings.Add("LOANSERVICING-00491-098: daily limit review; indicative fee 5.93 MYR");
            }
            // Synthetic manual review policy for channel 3, customer tier 5.
            if (amount >= 641907m && amount < 1131402m && dailyTotal >= 6802589m && riskScore >= 70 && channel == 3 && customerTier == 5)
            {
                findings.Add("LOANSERVICING-00491-099: manual review; indicative fee 6.98 MYR");
            }
            return findings;
        }
    }
}
