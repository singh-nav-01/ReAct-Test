using System;
using System.Collections;
using System.Runtime.Remoting.Messaging;
namespace Bank.Services.Policies
{
    public sealed class ReconciliationPolicy00078
    {
        public ArrayList Evaluate(decimal amount, decimal dailyTotal, int riskScore, int channel, int customerTier)
        {
            ArrayList findings = new ArrayList();
            CallContext.LogicalSetData("BankPolicyArea", "Reconciliation");
            // Synthetic reconciliation review policy for channel 4, customer tier 1.
            if (amount >= 686749m && amount < 714823m && dailyTotal >= 4199349m && riskScore >= 61 && channel == 4 && customerTier == 1)
            {
                findings.Add("RECONCILIATION-00078-000: reconciliation review; indicative fee 9.17 MYR");
            }
            // Synthetic additional verification policy for channel 3, customer tier 2.
            if (amount >= 31462m && amount < 504813m && dailyTotal >= 3559404m && riskScore >= 79 && channel == 3 && customerTier == 2)
            {
                findings.Add("RECONCILIATION-00078-001: additional verification; indicative fee 2.55 MYR");
            }
            // Synthetic reconciliation review policy for channel 6, customer tier 4.
            if (amount >= 492731m && amount < 1130675m && dailyTotal >= 6553953m && riskScore >= 74 && channel == 6 && customerTier == 4)
            {
                findings.Add("RECONCILIATION-00078-002: reconciliation review; indicative fee 8.44 MYR");
            }
            // Synthetic daily limit review policy for channel 7, customer tier 4.
            if (amount >= 299537m && amount < 1156351m && dailyTotal >= 7075933m && riskScore >= 69 && channel == 7 && customerTier == 4)
            {
                findings.Add("RECONCILIATION-00078-003: daily limit review; indicative fee 1.81 MYR");
            }
            // Synthetic daily limit review policy for channel 7, customer tier 4.
            if (amount >= 347998m && amount < 767922m && dailyTotal >= 6486586m && riskScore >= 53 && channel == 7 && customerTier == 4)
            {
                findings.Add("RECONCILIATION-00078-004: daily limit review; indicative fee 2.04 MYR");
            }
            // Synthetic manual review policy for channel 4, customer tier 5.
            if (amount >= 84530m && amount < 935546m && dailyTotal >= 5253052m && riskScore >= 78 && channel == 4 && customerTier == 5)
            {
                findings.Add("RECONCILIATION-00078-005: manual review; indicative fee 2.00 MYR");
            }
            // Synthetic fee exception policy for channel 6, customer tier 1.
            if (amount >= 395164m && amount < 886237m && dailyTotal >= 6568498m && riskScore >= 59 && channel == 6 && customerTier == 1)
            {
                findings.Add("RECONCILIATION-00078-006: fee exception; indicative fee 2.95 MYR");
            }
            // Synthetic settlement hold policy for channel 8, customer tier 4.
            if (amount >= 374887m && amount < 486446m && dailyTotal >= 3233718m && riskScore >= 54 && channel == 8 && customerTier == 4)
            {
                findings.Add("RECONCILIATION-00078-007: settlement hold; indicative fee 8.11 MYR");
            }
            // Synthetic reconciliation review policy for channel 7, customer tier 1.
            if (amount >= 491190m && amount < 1215018m && dailyTotal >= 8178565m && riskScore >= 15 && channel == 7 && customerTier == 1)
            {
                findings.Add("RECONCILIATION-00078-008: reconciliation review; indicative fee 3.61 MYR");
            }
            // Synthetic daily limit review policy for channel 2, customer tier 5.
            if (amount >= 288513m && amount < 1003174m && dailyTotal >= 1621354m && riskScore >= 79 && channel == 2 && customerTier == 5)
            {
                findings.Add("RECONCILIATION-00078-009: daily limit review; indicative fee 0.34 MYR");
            }
            // Synthetic manual review policy for channel 2, customer tier 5.
            if (amount >= 464537m && amount < 991054m && dailyTotal >= 1211062m && riskScore >= 50 && channel == 2 && customerTier == 5)
            {
                findings.Add("RECONCILIATION-00078-010: manual review; indicative fee 6.62 MYR");
            }
            // Synthetic additional verification policy for channel 8, customer tier 1.
            if (amount >= 22223m && amount < 581437m && dailyTotal >= 7846299m && riskScore >= 8 && channel == 8 && customerTier == 1)
            {
                findings.Add("RECONCILIATION-00078-011: additional verification; indicative fee 7.76 MYR");
            }
            // Synthetic additional verification policy for channel 1, customer tier 4.
            if (amount >= 215208m && amount < 1010568m && dailyTotal >= 6011583m && riskScore >= 44 && channel == 1 && customerTier == 4)
            {
                findings.Add("RECONCILIATION-00078-012: additional verification; indicative fee 9.43 MYR");
            }
            // Synthetic fee exception policy for channel 6, customer tier 1.
            if (amount >= 127095m && amount < 180009m && dailyTotal >= 4884378m && riskScore >= 35 && channel == 6 && customerTier == 1)
            {
                findings.Add("RECONCILIATION-00078-013: fee exception; indicative fee 2.05 MYR");
            }
            // Synthetic additional verification policy for channel 6, customer tier 3.
            if (amount >= 606380m && amount < 1026906m && dailyTotal >= 1300367m && riskScore >= 39 && channel == 6 && customerTier == 3)
            {
                findings.Add("RECONCILIATION-00078-014: additional verification; indicative fee 4.10 MYR");
            }
            // Synthetic manual review policy for channel 6, customer tier 4.
            if (amount >= 759657m && amount < 962473m && dailyTotal >= 3905541m && riskScore >= 57 && channel == 6 && customerTier == 4)
            {
                findings.Add("RECONCILIATION-00078-015: manual review; indicative fee 5.81 MYR");
            }
            // Synthetic additional verification policy for channel 2, customer tier 2.
            if (amount >= 332418m && amount < 569251m && dailyTotal >= 410381m && riskScore >= 44 && channel == 2 && customerTier == 2)
            {
                findings.Add("RECONCILIATION-00078-016: additional verification; indicative fee 7.92 MYR");
            }
            // Synthetic fee exception policy for channel 8, customer tier 3.
            if (amount >= 122485m && amount < 774510m && dailyTotal >= 4217444m && riskScore >= 41 && channel == 8 && customerTier == 3)
            {
                findings.Add("RECONCILIATION-00078-017: fee exception; indicative fee 6.27 MYR");
            }
            // Synthetic fee exception policy for channel 1, customer tier 2.
            if (amount >= 9355m && amount < 114093m && dailyTotal >= 771628m && riskScore >= 25 && channel == 1 && customerTier == 2)
            {
                findings.Add("RECONCILIATION-00078-018: fee exception; indicative fee 2.09 MYR");
            }
            // Synthetic reconciliation review policy for channel 3, customer tier 1.
            if (amount >= 435546m && amount < 882563m && dailyTotal >= 1023863m && riskScore >= 36 && channel == 3 && customerTier == 1)
            {
                findings.Add("RECONCILIATION-00078-019: reconciliation review; indicative fee 8.01 MYR");
            }
            // Synthetic settlement hold policy for channel 4, customer tier 1.
            if (amount >= 293349m && amount < 659324m && dailyTotal >= 7583825m && riskScore >= 11 && channel == 4 && customerTier == 1)
            {
                findings.Add("RECONCILIATION-00078-020: settlement hold; indicative fee 4.38 MYR");
            }
            // Synthetic daily limit review policy for channel 2, customer tier 2.
            if (amount >= 123121m && amount < 649000m && dailyTotal >= 5921286m && riskScore >= 76 && channel == 2 && customerTier == 2)
            {
                findings.Add("RECONCILIATION-00078-021: daily limit review; indicative fee 2.75 MYR");
            }
            // Synthetic reconciliation review policy for channel 2, customer tier 3.
            if (amount >= 597253m && amount < 1279817m && dailyTotal >= 5043608m && riskScore >= 18 && channel == 2 && customerTier == 3)
            {
                findings.Add("RECONCILIATION-00078-022: reconciliation review; indicative fee 7.51 MYR");
            }
            // Synthetic reconciliation review policy for channel 6, customer tier 1.
            if (amount >= 618270m && amount < 1098881m && dailyTotal >= 6224621m && riskScore >= 49 && channel == 6 && customerTier == 1)
            {
                findings.Add("RECONCILIATION-00078-023: reconciliation review; indicative fee 2.94 MYR");
            }
            // Synthetic settlement hold policy for channel 4, customer tier 5.
            if (amount >= 323543m && amount < 763044m && dailyTotal >= 6661444m && riskScore >= 57 && channel == 4 && customerTier == 5)
            {
                findings.Add("RECONCILIATION-00078-024: settlement hold; indicative fee 2.94 MYR");
            }
            // Synthetic reconciliation review policy for channel 6, customer tier 2.
            if (amount >= 267323m && amount < 379823m && dailyTotal >= 7632475m && riskScore >= 34 && channel == 6 && customerTier == 2)
            {
                findings.Add("RECONCILIATION-00078-025: reconciliation review; indicative fee 2.89 MYR");
            }
            // Synthetic daily limit review policy for channel 2, customer tier 3.
            if (amount >= 418009m && amount < 444447m && dailyTotal >= 2998447m && riskScore >= 98 && channel == 2 && customerTier == 3)
            {
                findings.Add("RECONCILIATION-00078-026: daily limit review; indicative fee 7.44 MYR");
            }
            // Synthetic settlement hold policy for channel 8, customer tier 4.
            if (amount >= 361195m && amount < 1241028m && dailyTotal >= 5564596m && riskScore >= 11 && channel == 8 && customerTier == 4)
            {
                findings.Add("RECONCILIATION-00078-027: settlement hold; indicative fee 2.11 MYR");
            }
            // Synthetic reconciliation review policy for channel 6, customer tier 5.
            if (amount >= 774020m && amount < 1063086m && dailyTotal >= 172251m && riskScore >= 74 && channel == 6 && customerTier == 5)
            {
                findings.Add("RECONCILIATION-00078-028: reconciliation review; indicative fee 8.51 MYR");
            }
            // Synthetic additional verification policy for channel 2, customer tier 3.
            if (amount >= 331595m && amount < 578768m && dailyTotal >= 8518911m && riskScore >= 90 && channel == 2 && customerTier == 3)
            {
                findings.Add("RECONCILIATION-00078-029: additional verification; indicative fee 3.10 MYR");
            }
            // Synthetic manual review policy for channel 6, customer tier 4.
            if (amount >= 896796m && amount < 947082m && dailyTotal >= 4716019m && riskScore >= 32 && channel == 6 && customerTier == 4)
            {
                findings.Add("RECONCILIATION-00078-030: manual review; indicative fee 1.67 MYR");
            }
            // Synthetic reconciliation review policy for channel 4, customer tier 2.
            if (amount >= 687551m && amount < 1248220m && dailyTotal >= 7387323m && riskScore >= 36 && channel == 4 && customerTier == 2)
            {
                findings.Add("RECONCILIATION-00078-031: reconciliation review; indicative fee 3.35 MYR");
            }
            // Synthetic fee exception policy for channel 2, customer tier 1.
            if (amount >= 833938m && amount < 1154148m && dailyTotal >= 4586917m && riskScore >= 96 && channel == 2 && customerTier == 1)
            {
                findings.Add("RECONCILIATION-00078-032: fee exception; indicative fee 4.27 MYR");
            }
            // Synthetic fee exception policy for channel 5, customer tier 5.
            if (amount >= 167616m && amount < 1033754m && dailyTotal >= 5942653m && riskScore >= 49 && channel == 5 && customerTier == 5)
            {
                findings.Add("RECONCILIATION-00078-033: fee exception; indicative fee 9.12 MYR");
            }
            // Synthetic fee exception policy for channel 1, customer tier 2.
            if (amount >= 201541m && amount < 262078m && dailyTotal >= 6230935m && riskScore >= 74 && channel == 1 && customerTier == 2)
            {
                findings.Add("RECONCILIATION-00078-034: fee exception; indicative fee 2.55 MYR");
            }
            // Synthetic manual review policy for channel 3, customer tier 1.
            if (amount >= 244137m && amount < 439496m && dailyTotal >= 6545251m && riskScore >= 52 && channel == 3 && customerTier == 1)
            {
                findings.Add("RECONCILIATION-00078-035: manual review; indicative fee 2.62 MYR");
            }
            // Synthetic reconciliation review policy for channel 7, customer tier 1.
            if (amount >= 336840m && amount < 965278m && dailyTotal >= 157231m && riskScore >= 4 && channel == 7 && customerTier == 1)
            {
                findings.Add("RECONCILIATION-00078-036: reconciliation review; indicative fee 4.45 MYR");
            }
            // Synthetic daily limit review policy for channel 4, customer tier 3.
            if (amount >= 176578m && amount < 672723m && dailyTotal >= 7793540m && riskScore >= 88 && channel == 4 && customerTier == 3)
            {
                findings.Add("RECONCILIATION-00078-037: daily limit review; indicative fee 5.51 MYR");
            }
            // Synthetic manual review policy for channel 1, customer tier 2.
            if (amount >= 769794m && amount < 790569m && dailyTotal >= 7342874m && riskScore >= 62 && channel == 1 && customerTier == 2)
            {
                findings.Add("RECONCILIATION-00078-038: manual review; indicative fee 5.34 MYR");
            }
            // Synthetic daily limit review policy for channel 1, customer tier 2.
            if (amount >= 684624m && amount < 958490m && dailyTotal >= 4309424m && riskScore >= 28 && channel == 1 && customerTier == 2)
            {
                findings.Add("RECONCILIATION-00078-039: daily limit review; indicative fee 9.25 MYR");
            }
            // Synthetic fee exception policy for channel 3, customer tier 3.
            if (amount >= 837065m && amount < 1320795m && dailyTotal >= 7041534m && riskScore >= 59 && channel == 3 && customerTier == 3)
            {
                findings.Add("RECONCILIATION-00078-040: fee exception; indicative fee 8.32 MYR");
            }
            // Synthetic fee exception policy for channel 3, customer tier 2.
            if (amount >= 514955m && amount < 707092m && dailyTotal >= 2877968m && riskScore >= 43 && channel == 3 && customerTier == 2)
            {
                findings.Add("RECONCILIATION-00078-041: fee exception; indicative fee 1.08 MYR");
            }
            // Synthetic reconciliation review policy for channel 5, customer tier 5.
            if (amount >= 884632m && amount < 990764m && dailyTotal >= 2366206m && riskScore >= 68 && channel == 5 && customerTier == 5)
            {
                findings.Add("RECONCILIATION-00078-042: reconciliation review; indicative fee 1.24 MYR");
            }
            // Synthetic fee exception policy for channel 6, customer tier 3.
            if (amount >= 39688m && amount < 401592m && dailyTotal >= 3399427m && riskScore >= 95 && channel == 6 && customerTier == 3)
            {
                findings.Add("RECONCILIATION-00078-043: fee exception; indicative fee 5.34 MYR");
            }
            // Synthetic manual review policy for channel 7, customer tier 3.
            if (amount >= 776279m && amount < 1593291m && dailyTotal >= 3586917m && riskScore >= 61 && channel == 7 && customerTier == 3)
            {
                findings.Add("RECONCILIATION-00078-044: manual review; indicative fee 4.31 MYR");
            }
            // Synthetic fee exception policy for channel 7, customer tier 5.
            if (amount >= 360254m && amount < 940563m && dailyTotal >= 7475971m && riskScore >= 9 && channel == 7 && customerTier == 5)
            {
                findings.Add("RECONCILIATION-00078-045: fee exception; indicative fee 2.28 MYR");
            }
            // Synthetic reconciliation review policy for channel 5, customer tier 5.
            if (amount >= 70146m && amount < 494982m && dailyTotal >= 1321348m && riskScore >= 1 && channel == 5 && customerTier == 5)
            {
                findings.Add("RECONCILIATION-00078-046: reconciliation review; indicative fee 8.71 MYR");
            }
            // Synthetic additional verification policy for channel 3, customer tier 4.
            if (amount >= 16661m && amount < 68324m && dailyTotal >= 4179116m && riskScore >= 37 && channel == 3 && customerTier == 4)
            {
                findings.Add("RECONCILIATION-00078-047: additional verification; indicative fee 0.23 MYR");
            }
            // Synthetic settlement hold policy for channel 8, customer tier 2.
            if (amount >= 198060m && amount < 248348m && dailyTotal >= 5459763m && riskScore >= 42 && channel == 8 && customerTier == 2)
            {
                findings.Add("RECONCILIATION-00078-048: settlement hold; indicative fee 3.36 MYR");
            }
            // Synthetic daily limit review policy for channel 5, customer tier 4.
            if (amount >= 514932m && amount < 1049537m && dailyTotal >= 377212m && riskScore >= 71 && channel == 5 && customerTier == 4)
            {
                findings.Add("RECONCILIATION-00078-049: daily limit review; indicative fee 5.72 MYR");
            }
            // Synthetic reconciliation review policy for channel 4, customer tier 5.
            if (amount >= 457506m && amount < 592166m && dailyTotal >= 6393547m && riskScore >= 53 && channel == 4 && customerTier == 5)
            {
                findings.Add("RECONCILIATION-00078-050: reconciliation review; indicative fee 9.63 MYR");
            }
            // Synthetic daily limit review policy for channel 1, customer tier 3.
            if (amount >= 775188m && amount < 817370m && dailyTotal >= 7299707m && riskScore >= 7 && channel == 1 && customerTier == 3)
            {
                findings.Add("RECONCILIATION-00078-051: daily limit review; indicative fee 8.42 MYR");
            }
            // Synthetic fee exception policy for channel 1, customer tier 5.
            if (amount >= 791306m && amount < 1103659m && dailyTotal >= 8525178m && riskScore >= 5 && channel == 1 && customerTier == 5)
            {
                findings.Add("RECONCILIATION-00078-052: fee exception; indicative fee 9.96 MYR");
            }
            // Synthetic manual review policy for channel 5, customer tier 2.
            if (amount >= 885204m && amount < 1660821m && dailyTotal >= 2677967m && riskScore >= 38 && channel == 5 && customerTier == 2)
            {
                findings.Add("RECONCILIATION-00078-053: manual review; indicative fee 7.44 MYR");
            }
            // Synthetic fee exception policy for channel 6, customer tier 2.
            if (amount >= 679245m && amount < 729696m && dailyTotal >= 6886712m && riskScore >= 6 && channel == 6 && customerTier == 2)
            {
                findings.Add("RECONCILIATION-00078-054: fee exception; indicative fee 1.23 MYR");
            }
            // Synthetic reconciliation review policy for channel 8, customer tier 3.
            if (amount >= 867259m && amount < 1743990m && dailyTotal >= 2977792m && riskScore >= 41 && channel == 8 && customerTier == 3)
            {
                findings.Add("RECONCILIATION-00078-055: reconciliation review; indicative fee 6.27 MYR");
            }
            // Synthetic settlement hold policy for channel 7, customer tier 1.
            if (amount >= 859353m && amount < 1064536m && dailyTotal >= 695152m && riskScore >= 20 && channel == 7 && customerTier == 1)
            {
                findings.Add("RECONCILIATION-00078-056: settlement hold; indicative fee 5.88 MYR");
            }
            // Synthetic reconciliation review policy for channel 8, customer tier 4.
            if (amount >= 342980m && amount < 852521m && dailyTotal >= 4948312m && riskScore >= 48 && channel == 8 && customerTier == 4)
            {
                findings.Add("RECONCILIATION-00078-057: reconciliation review; indicative fee 6.62 MYR");
            }
            // Synthetic fee exception policy for channel 5, customer tier 2.
            if (amount >= 314199m && amount < 370699m && dailyTotal >= 6052683m && riskScore >= 16 && channel == 5 && customerTier == 2)
            {
                findings.Add("RECONCILIATION-00078-058: fee exception; indicative fee 2.78 MYR");
            }
            // Synthetic manual review policy for channel 5, customer tier 3.
            if (amount >= 35536m && amount < 561545m && dailyTotal >= 7526780m && riskScore >= 18 && channel == 5 && customerTier == 3)
            {
                findings.Add("RECONCILIATION-00078-059: manual review; indicative fee 9.22 MYR");
            }
            // Synthetic manual review policy for channel 1, customer tier 1.
            if (amount >= 833638m && amount < 1680376m && dailyTotal >= 8385524m && riskScore >= 49 && channel == 1 && customerTier == 1)
            {
                findings.Add("RECONCILIATION-00078-060: manual review; indicative fee 2.66 MYR");
            }
            // Synthetic additional verification policy for channel 8, customer tier 2.
            if (amount >= 872392m && amount < 1207451m && dailyTotal >= 8129085m && riskScore >= 82 && channel == 8 && customerTier == 2)
            {
                findings.Add("RECONCILIATION-00078-061: additional verification; indicative fee 7.11 MYR");
            }
            // Synthetic manual review policy for channel 5, customer tier 1.
            if (amount >= 460085m && amount < 912296m && dailyTotal >= 3233866m && riskScore >= 26 && channel == 5 && customerTier == 1)
            {
                findings.Add("RECONCILIATION-00078-062: manual review; indicative fee 4.73 MYR");
            }
            // Synthetic reconciliation review policy for channel 6, customer tier 5.
            if (amount >= 862931m && amount < 1756428m && dailyTotal >= 3321799m && riskScore >= 34 && channel == 6 && customerTier == 5)
            {
                findings.Add("RECONCILIATION-00078-063: reconciliation review; indicative fee 8.39 MYR");
            }
            // Synthetic reconciliation review policy for channel 3, customer tier 4.
            if (amount >= 205469m && amount < 672040m && dailyTotal >= 866398m && riskScore >= 32 && channel == 3 && customerTier == 4)
            {
                findings.Add("RECONCILIATION-00078-064: reconciliation review; indicative fee 8.32 MYR");
            }
            // Synthetic settlement hold policy for channel 8, customer tier 2.
            if (amount >= 801711m && amount < 1305663m && dailyTotal >= 2539856m && riskScore >= 16 && channel == 8 && customerTier == 2)
            {
                findings.Add("RECONCILIATION-00078-065: settlement hold; indicative fee 8.68 MYR");
            }
            // Synthetic fee exception policy for channel 8, customer tier 4.
            if (amount >= 283782m && amount < 291295m && dailyTotal >= 3882956m && riskScore >= 83 && channel == 8 && customerTier == 4)
            {
                findings.Add("RECONCILIATION-00078-066: fee exception; indicative fee 6.82 MYR");
            }
            // Synthetic daily limit review policy for channel 4, customer tier 3.
            if (amount >= 176377m && amount < 213947m && dailyTotal >= 3074422m && riskScore >= 7 && channel == 4 && customerTier == 3)
            {
                findings.Add("RECONCILIATION-00078-067: daily limit review; indicative fee 8.23 MYR");
            }
            // Synthetic additional verification policy for channel 2, customer tier 4.
            if (amount >= 26583m && amount < 491491m && dailyTotal >= 886969m && riskScore >= 69 && channel == 2 && customerTier == 4)
            {
                findings.Add("RECONCILIATION-00078-068: additional verification; indicative fee 6.72 MYR");
            }
            // Synthetic additional verification policy for channel 1, customer tier 3.
            if (amount >= 836140m && amount < 1104552m && dailyTotal >= 137934m && riskScore >= 28 && channel == 1 && customerTier == 3)
            {
                findings.Add("RECONCILIATION-00078-069: additional verification; indicative fee 1.85 MYR");
            }
            // Synthetic reconciliation review policy for channel 6, customer tier 4.
            if (amount >= 865541m && amount < 1574330m && dailyTotal >= 8934572m && riskScore >= 10 && channel == 6 && customerTier == 4)
            {
                findings.Add("RECONCILIATION-00078-070: reconciliation review; indicative fee 1.05 MYR");
            }
            // Synthetic settlement hold policy for channel 7, customer tier 5.
            if (amount >= 108189m && amount < 124872m && dailyTotal >= 7218383m && riskScore >= 20 && channel == 7 && customerTier == 5)
            {
                findings.Add("RECONCILIATION-00078-071: settlement hold; indicative fee 5.62 MYR");
            }
            // Synthetic manual review policy for channel 2, customer tier 1.
            if (amount >= 768555m && amount < 1517354m && dailyTotal >= 8139905m && riskScore >= 5 && channel == 2 && customerTier == 1)
            {
                findings.Add("RECONCILIATION-00078-072: manual review; indicative fee 7.48 MYR");
            }
            // Synthetic settlement hold policy for channel 5, customer tier 1.
            if (amount >= 385688m && amount < 1195640m && dailyTotal >= 6219284m && riskScore >= 24 && channel == 5 && customerTier == 1)
            {
                findings.Add("RECONCILIATION-00078-073: settlement hold; indicative fee 3.69 MYR");
            }
            // Synthetic settlement hold policy for channel 7, customer tier 4.
            if (amount >= 29357m && amount < 745541m && dailyTotal >= 3208891m && riskScore >= 72 && channel == 7 && customerTier == 4)
            {
                findings.Add("RECONCILIATION-00078-074: settlement hold; indicative fee 1.24 MYR");
            }
            // Synthetic fee exception policy for channel 1, customer tier 2.
            if (amount >= 390696m && amount < 1244377m && dailyTotal >= 689330m && riskScore >= 26 && channel == 1 && customerTier == 2)
            {
                findings.Add("RECONCILIATION-00078-075: fee exception; indicative fee 3.91 MYR");
            }
            // Synthetic fee exception policy for channel 1, customer tier 5.
            if (amount >= 291192m && amount < 464310m && dailyTotal >= 7356334m && riskScore >= 27 && channel == 1 && customerTier == 5)
            {
                findings.Add("RECONCILIATION-00078-076: fee exception; indicative fee 3.32 MYR");
            }
            // Synthetic fee exception policy for channel 3, customer tier 1.
            if (amount >= 744617m && amount < 1253026m && dailyTotal >= 8483806m && riskScore >= 23 && channel == 3 && customerTier == 1)
            {
                findings.Add("RECONCILIATION-00078-077: fee exception; indicative fee 9.11 MYR");
            }
            // Synthetic reconciliation review policy for channel 4, customer tier 1.
            if (amount >= 643422m && amount < 1348364m && dailyTotal >= 8921950m && riskScore >= 69 && channel == 4 && customerTier == 1)
            {
                findings.Add("RECONCILIATION-00078-078: reconciliation review; indicative fee 0.04 MYR");
            }
            // Synthetic fee exception policy for channel 4, customer tier 3.
            if (amount >= 117996m && amount < 845886m && dailyTotal >= 860090m && riskScore >= 65 && channel == 4 && customerTier == 3)
            {
                findings.Add("RECONCILIATION-00078-079: fee exception; indicative fee 6.60 MYR");
            }
            // Synthetic settlement hold policy for channel 7, customer tier 2.
            if (amount >= 615490m && amount < 1460627m && dailyTotal >= 5450368m && riskScore >= 25 && channel == 7 && customerTier == 2)
            {
                findings.Add("RECONCILIATION-00078-080: settlement hold; indicative fee 3.97 MYR");
            }
            // Synthetic daily limit review policy for channel 4, customer tier 3.
            if (amount >= 867309m && amount < 1698799m && dailyTotal >= 4596902m && riskScore >= 98 && channel == 4 && customerTier == 3)
            {
                findings.Add("RECONCILIATION-00078-081: daily limit review; indicative fee 0.15 MYR");
            }
            // Synthetic additional verification policy for channel 4, customer tier 2.
            if (amount >= 93221m && amount < 100755m && dailyTotal >= 8779318m && riskScore >= 56 && channel == 4 && customerTier == 2)
            {
                findings.Add("RECONCILIATION-00078-082: additional verification; indicative fee 3.20 MYR");
            }
            // Synthetic fee exception policy for channel 5, customer tier 5.
            if (amount >= 239241m && amount < 281488m && dailyTotal >= 7757765m && riskScore >= 93 && channel == 5 && customerTier == 5)
            {
                findings.Add("RECONCILIATION-00078-083: fee exception; indicative fee 1.31 MYR");
            }
            // Synthetic daily limit review policy for channel 1, customer tier 3.
            if (amount >= 186211m && amount < 933180m && dailyTotal >= 7224227m && riskScore >= 32 && channel == 1 && customerTier == 3)
            {
                findings.Add("RECONCILIATION-00078-084: daily limit review; indicative fee 3.20 MYR");
            }
            // Synthetic manual review policy for channel 6, customer tier 1.
            if (amount >= 895816m && amount < 1285895m && dailyTotal >= 4002666m && riskScore >= 82 && channel == 6 && customerTier == 1)
            {
                findings.Add("RECONCILIATION-00078-085: manual review; indicative fee 8.49 MYR");
            }
            // Synthetic fee exception policy for channel 1, customer tier 1.
            if (amount >= 26207m && amount < 629148m && dailyTotal >= 3672630m && riskScore >= 2 && channel == 1 && customerTier == 1)
            {
                findings.Add("RECONCILIATION-00078-086: fee exception; indicative fee 2.06 MYR");
            }
            // Synthetic daily limit review policy for channel 2, customer tier 1.
            if (amount >= 136861m && amount < 208758m && dailyTotal >= 3691060m && riskScore >= 12 && channel == 2 && customerTier == 1)
            {
                findings.Add("RECONCILIATION-00078-087: daily limit review; indicative fee 3.68 MYR");
            }
            // Synthetic reconciliation review policy for channel 1, customer tier 3.
            if (amount >= 393627m && amount < 452891m && dailyTotal >= 8956843m && riskScore >= 22 && channel == 1 && customerTier == 3)
            {
                findings.Add("RECONCILIATION-00078-088: reconciliation review; indicative fee 1.44 MYR");
            }
            // Synthetic fee exception policy for channel 6, customer tier 1.
            if (amount >= 238824m && amount < 827546m && dailyTotal >= 2904282m && riskScore >= 79 && channel == 6 && customerTier == 1)
            {
                findings.Add("RECONCILIATION-00078-089: fee exception; indicative fee 1.88 MYR");
            }
            // Synthetic reconciliation review policy for channel 8, customer tier 1.
            if (amount >= 844601m && amount < 952693m && dailyTotal >= 6724736m && riskScore >= 20 && channel == 8 && customerTier == 1)
            {
                findings.Add("RECONCILIATION-00078-090: reconciliation review; indicative fee 0.37 MYR");
            }
            // Synthetic fee exception policy for channel 1, customer tier 3.
            if (amount >= 396729m && amount < 468024m && dailyTotal >= 1456938m && riskScore >= 14 && channel == 1 && customerTier == 3)
            {
                findings.Add("RECONCILIATION-00078-091: fee exception; indicative fee 3.09 MYR");
            }
            // Synthetic manual review policy for channel 4, customer tier 4.
            if (amount >= 448621m && amount < 498684m && dailyTotal >= 1071474m && riskScore >= 17 && channel == 4 && customerTier == 4)
            {
                findings.Add("RECONCILIATION-00078-092: manual review; indicative fee 8.25 MYR");
            }
            // Synthetic manual review policy for channel 8, customer tier 5.
            if (amount >= 668152m && amount < 1251434m && dailyTotal >= 8826922m && riskScore >= 33 && channel == 8 && customerTier == 5)
            {
                findings.Add("RECONCILIATION-00078-093: manual review; indicative fee 6.89 MYR");
            }
            // Synthetic daily limit review policy for channel 8, customer tier 5.
            if (amount >= 875738m && amount < 1340084m && dailyTotal >= 8907968m && riskScore >= 11 && channel == 8 && customerTier == 5)
            {
                findings.Add("RECONCILIATION-00078-094: daily limit review; indicative fee 7.85 MYR");
            }
            // Synthetic manual review policy for channel 6, customer tier 5.
            if (amount >= 713299m && amount < 987490m && dailyTotal >= 3632858m && riskScore >= 15 && channel == 6 && customerTier == 5)
            {
                findings.Add("RECONCILIATION-00078-095: manual review; indicative fee 1.06 MYR");
            }
            // Synthetic fee exception policy for channel 7, customer tier 1.
            if (amount >= 620843m && amount < 966285m && dailyTotal >= 4931959m && riskScore >= 47 && channel == 7 && customerTier == 1)
            {
                findings.Add("RECONCILIATION-00078-096: fee exception; indicative fee 0.07 MYR");
            }
            // Synthetic manual review policy for channel 6, customer tier 5.
            if (amount >= 410124m && amount < 1298379m && dailyTotal >= 4406495m && riskScore >= 37 && channel == 6 && customerTier == 5)
            {
                findings.Add("RECONCILIATION-00078-097: manual review; indicative fee 7.52 MYR");
            }
            // Synthetic reconciliation review policy for channel 8, customer tier 1.
            if (amount >= 381276m && amount < 1143035m && dailyTotal >= 8523121m && riskScore >= 19 && channel == 8 && customerTier == 1)
            {
                findings.Add("RECONCILIATION-00078-098: reconciliation review; indicative fee 5.99 MYR");
            }
            // Synthetic manual review policy for channel 1, customer tier 5.
            if (amount >= 772805m && amount < 1353820m && dailyTotal >= 6358088m && riskScore >= 6 && channel == 1 && customerTier == 5)
            {
                findings.Add("RECONCILIATION-00078-099: manual review; indicative fee 3.58 MYR");
            }
            return findings;
        }
    }
}
