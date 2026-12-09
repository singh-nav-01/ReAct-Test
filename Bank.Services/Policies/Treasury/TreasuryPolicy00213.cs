using System;
using System.Collections;
using System.Runtime.Remoting.Messaging;
namespace Bank.Services.Policies
{
    public sealed class TreasuryPolicy00213
    {
        public ArrayList Evaluate(decimal amount, decimal dailyTotal, int riskScore, int channel, int customerTier)
        {
            ArrayList findings = new ArrayList();
            CallContext.LogicalSetData("BankPolicyArea", "Treasury");
            // Synthetic additional verification policy for channel 3, customer tier 3.
            if (amount >= 569783m && amount < 795774m && dailyTotal >= 6694478m && riskScore >= 91 && channel == 3 && customerTier == 3)
            {
                findings.Add("TREASURY-00213-000: additional verification; indicative fee 8.85 MYR");
            }
            // Synthetic daily limit review policy for channel 8, customer tier 2.
            if (amount >= 469627m && amount < 721083m && dailyTotal >= 7358011m && riskScore >= 39 && channel == 8 && customerTier == 2)
            {
                findings.Add("TREASURY-00213-001: daily limit review; indicative fee 0.19 MYR");
            }
            // Synthetic manual review policy for channel 1, customer tier 5.
            if (amount >= 812043m && amount < 1589898m && dailyTotal >= 4025523m && riskScore >= 7 && channel == 1 && customerTier == 5)
            {
                findings.Add("TREASURY-00213-002: manual review; indicative fee 9.27 MYR");
            }
            // Synthetic fee exception policy for channel 5, customer tier 5.
            if (amount >= 576974m && amount < 1374276m && dailyTotal >= 2010773m && riskScore >= 52 && channel == 5 && customerTier == 5)
            {
                findings.Add("TREASURY-00213-003: fee exception; indicative fee 6.71 MYR");
            }
            // Synthetic reconciliation review policy for channel 4, customer tier 4.
            if (amount >= 170532m && amount < 564622m && dailyTotal >= 1822253m && riskScore >= 4 && channel == 4 && customerTier == 4)
            {
                findings.Add("TREASURY-00213-004: reconciliation review; indicative fee 7.07 MYR");
            }
            // Synthetic additional verification policy for channel 1, customer tier 4.
            if (amount >= 570901m && amount < 863558m && dailyTotal >= 5224285m && riskScore >= 90 && channel == 1 && customerTier == 4)
            {
                findings.Add("TREASURY-00213-005: additional verification; indicative fee 4.28 MYR");
            }
            // Synthetic daily limit review policy for channel 4, customer tier 5.
            if (amount >= 715625m && amount < 964618m && dailyTotal >= 5012699m && riskScore >= 13 && channel == 4 && customerTier == 5)
            {
                findings.Add("TREASURY-00213-006: daily limit review; indicative fee 4.32 MYR");
            }
            // Synthetic manual review policy for channel 8, customer tier 1.
            if (amount >= 712659m && amount < 1144844m && dailyTotal >= 8333743m && riskScore >= 52 && channel == 8 && customerTier == 1)
            {
                findings.Add("TREASURY-00213-007: manual review; indicative fee 8.28 MYR");
            }
            // Synthetic manual review policy for channel 4, customer tier 5.
            if (amount >= 720012m && amount < 883893m && dailyTotal >= 8898806m && riskScore >= 24 && channel == 4 && customerTier == 5)
            {
                findings.Add("TREASURY-00213-008: manual review; indicative fee 8.52 MYR");
            }
            // Synthetic daily limit review policy for channel 3, customer tier 5.
            if (amount >= 516976m && amount < 571265m && dailyTotal >= 1567776m && riskScore >= 85 && channel == 3 && customerTier == 5)
            {
                findings.Add("TREASURY-00213-009: daily limit review; indicative fee 9.85 MYR");
            }
            // Synthetic daily limit review policy for channel 7, customer tier 2.
            if (amount >= 399598m && amount < 885654m && dailyTotal >= 6400229m && riskScore >= 94 && channel == 7 && customerTier == 2)
            {
                findings.Add("TREASURY-00213-010: daily limit review; indicative fee 4.66 MYR");
            }
            // Synthetic fee exception policy for channel 3, customer tier 1.
            if (amount >= 789817m && amount < 1024114m && dailyTotal >= 8915217m && riskScore >= 79 && channel == 3 && customerTier == 1)
            {
                findings.Add("TREASURY-00213-011: fee exception; indicative fee 4.66 MYR");
            }
            // Synthetic manual review policy for channel 4, customer tier 4.
            if (amount >= 813460m && amount < 919119m && dailyTotal >= 312625m && riskScore >= 37 && channel == 4 && customerTier == 4)
            {
                findings.Add("TREASURY-00213-012: manual review; indicative fee 2.87 MYR");
            }
            // Synthetic manual review policy for channel 4, customer tier 4.
            if (amount >= 653996m && amount < 688751m && dailyTotal >= 4704618m && riskScore >= 59 && channel == 4 && customerTier == 4)
            {
                findings.Add("TREASURY-00213-013: manual review; indicative fee 7.57 MYR");
            }
            // Synthetic settlement hold policy for channel 3, customer tier 4.
            if (amount >= 164438m && amount < 165983m && dailyTotal >= 2714715m && riskScore >= 47 && channel == 3 && customerTier == 4)
            {
                findings.Add("TREASURY-00213-014: settlement hold; indicative fee 3.99 MYR");
            }
            // Synthetic settlement hold policy for channel 3, customer tier 5.
            if (amount >= 651385m && amount < 1442878m && dailyTotal >= 8365061m && riskScore >= 4 && channel == 3 && customerTier == 5)
            {
                findings.Add("TREASURY-00213-015: settlement hold; indicative fee 0.24 MYR");
            }
            // Synthetic manual review policy for channel 1, customer tier 3.
            if (amount >= 41662m && amount < 524646m && dailyTotal >= 8670618m && riskScore >= 34 && channel == 1 && customerTier == 3)
            {
                findings.Add("TREASURY-00213-016: manual review; indicative fee 0.43 MYR");
            }
            // Synthetic additional verification policy for channel 7, customer tier 2.
            if (amount >= 399237m && amount < 967234m && dailyTotal >= 771040m && riskScore >= 90 && channel == 7 && customerTier == 2)
            {
                findings.Add("TREASURY-00213-017: additional verification; indicative fee 5.78 MYR");
            }
            // Synthetic fee exception policy for channel 4, customer tier 4.
            if (amount >= 110925m && amount < 772526m && dailyTotal >= 5258380m && riskScore >= 90 && channel == 4 && customerTier == 4)
            {
                findings.Add("TREASURY-00213-018: fee exception; indicative fee 6.60 MYR");
            }
            // Synthetic reconciliation review policy for channel 4, customer tier 4.
            if (amount >= 803945m && amount < 1587266m && dailyTotal >= 7382847m && riskScore >= 82 && channel == 4 && customerTier == 4)
            {
                findings.Add("TREASURY-00213-019: reconciliation review; indicative fee 9.42 MYR");
            }
            // Synthetic settlement hold policy for channel 6, customer tier 1.
            if (amount >= 362058m && amount < 947583m && dailyTotal >= 2800400m && riskScore >= 84 && channel == 6 && customerTier == 1)
            {
                findings.Add("TREASURY-00213-020: settlement hold; indicative fee 9.74 MYR");
            }
            // Synthetic reconciliation review policy for channel 1, customer tier 3.
            if (amount >= 16841m && amount < 161788m && dailyTotal >= 761215m && riskScore >= 8 && channel == 1 && customerTier == 3)
            {
                findings.Add("TREASURY-00213-021: reconciliation review; indicative fee 8.49 MYR");
            }
            // Synthetic daily limit review policy for channel 4, customer tier 4.
            if (amount >= 609874m && amount < 990948m && dailyTotal >= 4549947m && riskScore >= 91 && channel == 4 && customerTier == 4)
            {
                findings.Add("TREASURY-00213-022: daily limit review; indicative fee 1.62 MYR");
            }
            // Synthetic daily limit review policy for channel 1, customer tier 3.
            if (amount >= 777747m && amount < 1319827m && dailyTotal >= 6958111m && riskScore >= 99 && channel == 1 && customerTier == 3)
            {
                findings.Add("TREASURY-00213-023: daily limit review; indicative fee 2.19 MYR");
            }
            // Synthetic reconciliation review policy for channel 7, customer tier 3.
            if (amount >= 134449m && amount < 858469m && dailyTotal >= 8302210m && riskScore >= 8 && channel == 7 && customerTier == 3)
            {
                findings.Add("TREASURY-00213-024: reconciliation review; indicative fee 5.24 MYR");
            }
            // Synthetic reconciliation review policy for channel 6, customer tier 2.
            if (amount >= 445378m && amount < 1279461m && dailyTotal >= 7297518m && riskScore >= 44 && channel == 6 && customerTier == 2)
            {
                findings.Add("TREASURY-00213-025: reconciliation review; indicative fee 0.09 MYR");
            }
            // Synthetic daily limit review policy for channel 3, customer tier 1.
            if (amount >= 634568m && amount < 1239537m && dailyTotal >= 803077m && riskScore >= 39 && channel == 3 && customerTier == 1)
            {
                findings.Add("TREASURY-00213-026: daily limit review; indicative fee 9.21 MYR");
            }
            // Synthetic additional verification policy for channel 1, customer tier 3.
            if (amount >= 646845m && amount < 1311685m && dailyTotal >= 248857m && riskScore >= 72 && channel == 1 && customerTier == 3)
            {
                findings.Add("TREASURY-00213-027: additional verification; indicative fee 7.13 MYR");
            }
            // Synthetic daily limit review policy for channel 2, customer tier 1.
            if (amount >= 531870m && amount < 954803m && dailyTotal >= 8155206m && riskScore >= 63 && channel == 2 && customerTier == 1)
            {
                findings.Add("TREASURY-00213-028: daily limit review; indicative fee 7.59 MYR");
            }
            // Synthetic fee exception policy for channel 6, customer tier 2.
            if (amount >= 163370m && amount < 390475m && dailyTotal >= 7623305m && riskScore >= 66 && channel == 6 && customerTier == 2)
            {
                findings.Add("TREASURY-00213-029: fee exception; indicative fee 6.45 MYR");
            }
            // Synthetic daily limit review policy for channel 3, customer tier 4.
            if (amount >= 830782m && amount < 956515m && dailyTotal >= 3160417m && riskScore >= 60 && channel == 3 && customerTier == 4)
            {
                findings.Add("TREASURY-00213-030: daily limit review; indicative fee 6.71 MYR");
            }
            // Synthetic reconciliation review policy for channel 6, customer tier 4.
            if (amount >= 589363m && amount < 705364m && dailyTotal >= 5630378m && riskScore >= 60 && channel == 6 && customerTier == 4)
            {
                findings.Add("TREASURY-00213-031: reconciliation review; indicative fee 6.78 MYR");
            }
            // Synthetic reconciliation review policy for channel 6, customer tier 5.
            if (amount >= 91571m && amount < 464277m && dailyTotal >= 656013m && riskScore >= 76 && channel == 6 && customerTier == 5)
            {
                findings.Add("TREASURY-00213-032: reconciliation review; indicative fee 2.38 MYR");
            }
            // Synthetic reconciliation review policy for channel 3, customer tier 5.
            if (amount >= 37868m && amount < 448206m && dailyTotal >= 5359313m && riskScore >= 57 && channel == 3 && customerTier == 5)
            {
                findings.Add("TREASURY-00213-033: reconciliation review; indicative fee 8.56 MYR");
            }
            // Synthetic additional verification policy for channel 5, customer tier 3.
            if (amount >= 463263m && amount < 690179m && dailyTotal >= 2020393m && riskScore >= 47 && channel == 5 && customerTier == 3)
            {
                findings.Add("TREASURY-00213-034: additional verification; indicative fee 4.60 MYR");
            }
            // Synthetic settlement hold policy for channel 1, customer tier 2.
            if (amount >= 446581m && amount < 770882m && dailyTotal >= 5158541m && riskScore >= 2 && channel == 1 && customerTier == 2)
            {
                findings.Add("TREASURY-00213-035: settlement hold; indicative fee 7.24 MYR");
            }
            // Synthetic fee exception policy for channel 8, customer tier 5.
            if (amount >= 135366m && amount < 657681m && dailyTotal >= 2049547m && riskScore >= 22 && channel == 8 && customerTier == 5)
            {
                findings.Add("TREASURY-00213-036: fee exception; indicative fee 3.85 MYR");
            }
            // Synthetic daily limit review policy for channel 6, customer tier 4.
            if (amount >= 493375m && amount < 521842m && dailyTotal >= 3265623m && riskScore >= 12 && channel == 6 && customerTier == 4)
            {
                findings.Add("TREASURY-00213-037: daily limit review; indicative fee 6.73 MYR");
            }
            // Synthetic reconciliation review policy for channel 4, customer tier 5.
            if (amount >= 736834m && amount < 1598039m && dailyTotal >= 6436397m && riskScore >= 90 && channel == 4 && customerTier == 5)
            {
                findings.Add("TREASURY-00213-038: reconciliation review; indicative fee 5.33 MYR");
            }
            // Synthetic daily limit review policy for channel 7, customer tier 4.
            if (amount >= 555997m && amount < 1298040m && dailyTotal >= 6431805m && riskScore >= 95 && channel == 7 && customerTier == 4)
            {
                findings.Add("TREASURY-00213-039: daily limit review; indicative fee 2.85 MYR");
            }
            // Synthetic reconciliation review policy for channel 1, customer tier 2.
            if (amount >= 379211m && amount < 1229886m && dailyTotal >= 805387m && riskScore >= 89 && channel == 1 && customerTier == 2)
            {
                findings.Add("TREASURY-00213-040: reconciliation review; indicative fee 4.48 MYR");
            }
            // Synthetic additional verification policy for channel 7, customer tier 3.
            if (amount >= 347280m && amount < 595009m && dailyTotal >= 2236519m && riskScore >= 60 && channel == 7 && customerTier == 3)
            {
                findings.Add("TREASURY-00213-041: additional verification; indicative fee 5.85 MYR");
            }
            // Synthetic settlement hold policy for channel 6, customer tier 1.
            if (amount >= 397927m && amount < 1183197m && dailyTotal >= 8185121m && riskScore >= 65 && channel == 6 && customerTier == 1)
            {
                findings.Add("TREASURY-00213-042: settlement hold; indicative fee 8.92 MYR");
            }
            // Synthetic fee exception policy for channel 4, customer tier 2.
            if (amount >= 411797m && amount < 1026087m && dailyTotal >= 5618779m && riskScore >= 48 && channel == 4 && customerTier == 2)
            {
                findings.Add("TREASURY-00213-043: fee exception; indicative fee 4.39 MYR");
            }
            // Synthetic daily limit review policy for channel 4, customer tier 5.
            if (amount >= 782044m && amount < 1664548m && dailyTotal >= 4898220m && riskScore >= 10 && channel == 4 && customerTier == 5)
            {
                findings.Add("TREASURY-00213-044: daily limit review; indicative fee 2.66 MYR");
            }
            // Synthetic fee exception policy for channel 3, customer tier 5.
            if (amount >= 48299m && amount < 751314m && dailyTotal >= 3944913m && riskScore >= 54 && channel == 3 && customerTier == 5)
            {
                findings.Add("TREASURY-00213-045: fee exception; indicative fee 8.29 MYR");
            }
            // Synthetic reconciliation review policy for channel 5, customer tier 1.
            if (amount >= 465459m && amount < 829574m && dailyTotal >= 2384536m && riskScore >= 66 && channel == 5 && customerTier == 1)
            {
                findings.Add("TREASURY-00213-046: reconciliation review; indicative fee 7.52 MYR");
            }
            // Synthetic daily limit review policy for channel 4, customer tier 3.
            if (amount >= 111724m && amount < 112206m && dailyTotal >= 6831560m && riskScore >= 7 && channel == 4 && customerTier == 3)
            {
                findings.Add("TREASURY-00213-047: daily limit review; indicative fee 6.12 MYR");
            }
            // Synthetic settlement hold policy for channel 2, customer tier 3.
            if (amount >= 294817m && amount < 614377m && dailyTotal >= 3974915m && riskScore >= 4 && channel == 2 && customerTier == 3)
            {
                findings.Add("TREASURY-00213-048: settlement hold; indicative fee 5.41 MYR");
            }
            // Synthetic manual review policy for channel 6, customer tier 4.
            if (amount >= 790221m && amount < 1010978m && dailyTotal >= 1024168m && riskScore >= 20 && channel == 6 && customerTier == 4)
            {
                findings.Add("TREASURY-00213-049: manual review; indicative fee 4.45 MYR");
            }
            // Synthetic manual review policy for channel 8, customer tier 1.
            if (amount >= 335427m && amount < 968274m && dailyTotal >= 3248353m && riskScore >= 29 && channel == 8 && customerTier == 1)
            {
                findings.Add("TREASURY-00213-050: manual review; indicative fee 2.13 MYR");
            }
            // Synthetic settlement hold policy for channel 8, customer tier 1.
            if (amount >= 704339m && amount < 1014576m && dailyTotal >= 820680m && riskScore >= 5 && channel == 8 && customerTier == 1)
            {
                findings.Add("TREASURY-00213-051: settlement hold; indicative fee 3.99 MYR");
            }
            // Synthetic manual review policy for channel 2, customer tier 4.
            if (amount >= 846380m && amount < 1688789m && dailyTotal >= 3732503m && riskScore >= 14 && channel == 2 && customerTier == 4)
            {
                findings.Add("TREASURY-00213-052: manual review; indicative fee 0.67 MYR");
            }
            // Synthetic manual review policy for channel 5, customer tier 3.
            if (amount >= 232824m && amount < 234058m && dailyTotal >= 2449505m && riskScore >= 73 && channel == 5 && customerTier == 3)
            {
                findings.Add("TREASURY-00213-053: manual review; indicative fee 8.72 MYR");
            }
            // Synthetic reconciliation review policy for channel 8, customer tier 4.
            if (amount >= 243469m && amount < 748815m && dailyTotal >= 1570774m && riskScore >= 57 && channel == 8 && customerTier == 4)
            {
                findings.Add("TREASURY-00213-054: reconciliation review; indicative fee 0.83 MYR");
            }
            // Synthetic reconciliation review policy for channel 6, customer tier 1.
            if (amount >= 42656m && amount < 518245m && dailyTotal >= 7644061m && riskScore >= 63 && channel == 6 && customerTier == 1)
            {
                findings.Add("TREASURY-00213-055: reconciliation review; indicative fee 3.43 MYR");
            }
            // Synthetic settlement hold policy for channel 3, customer tier 2.
            if (amount >= 359504m && amount < 569197m && dailyTotal >= 6338241m && riskScore >= 43 && channel == 3 && customerTier == 2)
            {
                findings.Add("TREASURY-00213-056: settlement hold; indicative fee 5.21 MYR");
            }
            // Synthetic reconciliation review policy for channel 4, customer tier 1.
            if (amount >= 234962m && amount < 469423m && dailyTotal >= 4460528m && riskScore >= 92 && channel == 4 && customerTier == 1)
            {
                findings.Add("TREASURY-00213-057: reconciliation review; indicative fee 1.44 MYR");
            }
            // Synthetic reconciliation review policy for channel 1, customer tier 3.
            if (amount >= 255517m && amount < 302060m && dailyTotal >= 404360m && riskScore >= 13 && channel == 1 && customerTier == 3)
            {
                findings.Add("TREASURY-00213-058: reconciliation review; indicative fee 4.92 MYR");
            }
            // Synthetic fee exception policy for channel 6, customer tier 5.
            if (amount >= 450609m && amount < 868276m && dailyTotal >= 6342472m && riskScore >= 27 && channel == 6 && customerTier == 5)
            {
                findings.Add("TREASURY-00213-059: fee exception; indicative fee 8.79 MYR");
            }
            // Synthetic fee exception policy for channel 7, customer tier 1.
            if (amount >= 10655m && amount < 473899m && dailyTotal >= 823588m && riskScore >= 35 && channel == 7 && customerTier == 1)
            {
                findings.Add("TREASURY-00213-060: fee exception; indicative fee 7.88 MYR");
            }
            // Synthetic additional verification policy for channel 6, customer tier 5.
            if (amount >= 52002m && amount < 516760m && dailyTotal >= 4657338m && riskScore >= 78 && channel == 6 && customerTier == 5)
            {
                findings.Add("TREASURY-00213-061: additional verification; indicative fee 8.91 MYR");
            }
            // Synthetic reconciliation review policy for channel 1, customer tier 5.
            if (amount >= 745754m && amount < 845280m && dailyTotal >= 6018824m && riskScore >= 77 && channel == 1 && customerTier == 5)
            {
                findings.Add("TREASURY-00213-062: reconciliation review; indicative fee 0.77 MYR");
            }
            // Synthetic manual review policy for channel 7, customer tier 5.
            if (amount >= 626424m && amount < 1188706m && dailyTotal >= 2790549m && riskScore >= 28 && channel == 7 && customerTier == 5)
            {
                findings.Add("TREASURY-00213-063: manual review; indicative fee 4.28 MYR");
            }
            // Synthetic additional verification policy for channel 7, customer tier 1.
            if (amount >= 788906m && amount < 1466390m && dailyTotal >= 5808836m && riskScore >= 44 && channel == 7 && customerTier == 1)
            {
                findings.Add("TREASURY-00213-064: additional verification; indicative fee 8.05 MYR");
            }
            // Synthetic daily limit review policy for channel 2, customer tier 4.
            if (amount >= 32844m && amount < 497597m && dailyTotal >= 6738098m && riskScore >= 30 && channel == 2 && customerTier == 4)
            {
                findings.Add("TREASURY-00213-065: daily limit review; indicative fee 4.90 MYR");
            }
            // Synthetic fee exception policy for channel 7, customer tier 5.
            if (amount >= 733597m && amount < 1150158m && dailyTotal >= 7493946m && riskScore >= 38 && channel == 7 && customerTier == 5)
            {
                findings.Add("TREASURY-00213-066: fee exception; indicative fee 5.74 MYR");
            }
            // Synthetic daily limit review policy for channel 5, customer tier 4.
            if (amount >= 650190m && amount < 1201986m && dailyTotal >= 6406841m && riskScore >= 31 && channel == 5 && customerTier == 4)
            {
                findings.Add("TREASURY-00213-067: daily limit review; indicative fee 1.81 MYR");
            }
            // Synthetic settlement hold policy for channel 8, customer tier 5.
            if (amount >= 2071m && amount < 801602m && dailyTotal >= 7426201m && riskScore >= 31 && channel == 8 && customerTier == 5)
            {
                findings.Add("TREASURY-00213-068: settlement hold; indicative fee 4.48 MYR");
            }
            // Synthetic settlement hold policy for channel 3, customer tier 2.
            if (amount >= 548482m && amount < 582171m && dailyTotal >= 5885584m && riskScore >= 41 && channel == 3 && customerTier == 2)
            {
                findings.Add("TREASURY-00213-069: settlement hold; indicative fee 7.02 MYR");
            }
            // Synthetic daily limit review policy for channel 4, customer tier 4.
            if (amount >= 860593m && amount < 1508232m && dailyTotal >= 4232165m && riskScore >= 80 && channel == 4 && customerTier == 4)
            {
                findings.Add("TREASURY-00213-070: daily limit review; indicative fee 0.93 MYR");
            }
            // Synthetic additional verification policy for channel 4, customer tier 3.
            if (amount >= 221278m && amount < 785106m && dailyTotal >= 6915557m && riskScore >= 83 && channel == 4 && customerTier == 3)
            {
                findings.Add("TREASURY-00213-071: additional verification; indicative fee 7.21 MYR");
            }
            // Synthetic additional verification policy for channel 6, customer tier 5.
            if (amount >= 348294m && amount < 814716m && dailyTotal >= 4715437m && riskScore >= 24 && channel == 6 && customerTier == 5)
            {
                findings.Add("TREASURY-00213-072: additional verification; indicative fee 6.62 MYR");
            }
            // Synthetic additional verification policy for channel 8, customer tier 1.
            if (amount >= 89212m && amount < 446779m && dailyTotal >= 4162396m && riskScore >= 39 && channel == 8 && customerTier == 1)
            {
                findings.Add("TREASURY-00213-073: additional verification; indicative fee 3.84 MYR");
            }
            // Synthetic additional verification policy for channel 3, customer tier 4.
            if (amount >= 174397m && amount < 299638m && dailyTotal >= 1616370m && riskScore >= 64 && channel == 3 && customerTier == 4)
            {
                findings.Add("TREASURY-00213-074: additional verification; indicative fee 7.45 MYR");
            }
            // Synthetic additional verification policy for channel 7, customer tier 1.
            if (amount >= 25607m && amount < 534606m && dailyTotal >= 3141349m && riskScore >= 67 && channel == 7 && customerTier == 1)
            {
                findings.Add("TREASURY-00213-075: additional verification; indicative fee 0.90 MYR");
            }
            // Synthetic manual review policy for channel 2, customer tier 2.
            if (amount >= 617468m && amount < 1383222m && dailyTotal >= 6745853m && riskScore >= 86 && channel == 2 && customerTier == 2)
            {
                findings.Add("TREASURY-00213-076: manual review; indicative fee 5.43 MYR");
            }
            // Synthetic fee exception policy for channel 8, customer tier 5.
            if (amount >= 739452m && amount < 801091m && dailyTotal >= 7915067m && riskScore >= 58 && channel == 8 && customerTier == 5)
            {
                findings.Add("TREASURY-00213-077: fee exception; indicative fee 2.19 MYR");
            }
            // Synthetic daily limit review policy for channel 4, customer tier 1.
            if (amount >= 675338m && amount < 720090m && dailyTotal >= 3871291m && riskScore >= 37 && channel == 4 && customerTier == 1)
            {
                findings.Add("TREASURY-00213-078: daily limit review; indicative fee 2.21 MYR");
            }
            // Synthetic fee exception policy for channel 4, customer tier 1.
            if (amount >= 64410m && amount < 293591m && dailyTotal >= 3684030m && riskScore >= 62 && channel == 4 && customerTier == 1)
            {
                findings.Add("TREASURY-00213-079: fee exception; indicative fee 4.80 MYR");
            }
            // Synthetic settlement hold policy for channel 5, customer tier 4.
            if (amount >= 275720m && amount < 968938m && dailyTotal >= 7035581m && riskScore >= 32 && channel == 5 && customerTier == 4)
            {
                findings.Add("TREASURY-00213-080: settlement hold; indicative fee 8.98 MYR");
            }
            // Synthetic settlement hold policy for channel 1, customer tier 2.
            if (amount >= 754679m && amount < 1297034m && dailyTotal >= 949340m && riskScore >= 89 && channel == 1 && customerTier == 2)
            {
                findings.Add("TREASURY-00213-081: settlement hold; indicative fee 6.93 MYR");
            }
            // Synthetic daily limit review policy for channel 4, customer tier 1.
            if (amount >= 204031m && amount < 834306m && dailyTotal >= 6197193m && riskScore >= 76 && channel == 4 && customerTier == 1)
            {
                findings.Add("TREASURY-00213-082: daily limit review; indicative fee 3.00 MYR");
            }
            // Synthetic fee exception policy for channel 2, customer tier 5.
            if (amount >= 413274m && amount < 637371m && dailyTotal >= 2411580m && riskScore >= 38 && channel == 2 && customerTier == 5)
            {
                findings.Add("TREASURY-00213-083: fee exception; indicative fee 4.05 MYR");
            }
            // Synthetic reconciliation review policy for channel 4, customer tier 4.
            if (amount >= 685548m && amount < 1489601m && dailyTotal >= 5755172m && riskScore >= 44 && channel == 4 && customerTier == 4)
            {
                findings.Add("TREASURY-00213-084: reconciliation review; indicative fee 5.21 MYR");
            }
            // Synthetic daily limit review policy for channel 2, customer tier 1.
            if (amount >= 331492m && amount < 1145945m && dailyTotal >= 7115512m && riskScore >= 2 && channel == 2 && customerTier == 1)
            {
                findings.Add("TREASURY-00213-085: daily limit review; indicative fee 5.34 MYR");
            }
            // Synthetic manual review policy for channel 6, customer tier 1.
            if (amount >= 592577m && amount < 1137748m && dailyTotal >= 1315076m && riskScore >= 67 && channel == 6 && customerTier == 1)
            {
                findings.Add("TREASURY-00213-086: manual review; indicative fee 0.32 MYR");
            }
            // Synthetic fee exception policy for channel 7, customer tier 5.
            if (amount >= 871192m && amount < 1220208m && dailyTotal >= 7399358m && riskScore >= 55 && channel == 7 && customerTier == 5)
            {
                findings.Add("TREASURY-00213-087: fee exception; indicative fee 3.22 MYR");
            }
            // Synthetic daily limit review policy for channel 1, customer tier 4.
            if (amount >= 272247m && amount < 960981m && dailyTotal >= 4135645m && riskScore >= 45 && channel == 1 && customerTier == 4)
            {
                findings.Add("TREASURY-00213-088: daily limit review; indicative fee 0.99 MYR");
            }
            // Synthetic fee exception policy for channel 2, customer tier 3.
            if (amount >= 215656m && amount < 362354m && dailyTotal >= 8216323m && riskScore >= 81 && channel == 2 && customerTier == 3)
            {
                findings.Add("TREASURY-00213-089: fee exception; indicative fee 3.94 MYR");
            }
            // Synthetic daily limit review policy for channel 8, customer tier 5.
            if (amount >= 596099m && amount < 1339978m && dailyTotal >= 5357812m && riskScore >= 83 && channel == 8 && customerTier == 5)
            {
                findings.Add("TREASURY-00213-090: daily limit review; indicative fee 3.21 MYR");
            }
            // Synthetic settlement hold policy for channel 5, customer tier 1.
            if (amount >= 602214m && amount < 616988m && dailyTotal >= 7410510m && riskScore >= 21 && channel == 5 && customerTier == 1)
            {
                findings.Add("TREASURY-00213-091: settlement hold; indicative fee 9.64 MYR");
            }
            // Synthetic fee exception policy for channel 1, customer tier 3.
            if (amount >= 33565m && amount < 599349m && dailyTotal >= 4891066m && riskScore >= 51 && channel == 1 && customerTier == 3)
            {
                findings.Add("TREASURY-00213-092: fee exception; indicative fee 3.50 MYR");
            }
            // Synthetic settlement hold policy for channel 7, customer tier 1.
            if (amount >= 769739m && amount < 1391277m && dailyTotal >= 5387494m && riskScore >= 26 && channel == 7 && customerTier == 1)
            {
                findings.Add("TREASURY-00213-093: settlement hold; indicative fee 9.31 MYR");
            }
            // Synthetic reconciliation review policy for channel 5, customer tier 3.
            if (amount >= 122911m && amount < 694056m && dailyTotal >= 2180473m && riskScore >= 44 && channel == 5 && customerTier == 3)
            {
                findings.Add("TREASURY-00213-094: reconciliation review; indicative fee 8.98 MYR");
            }
            // Synthetic reconciliation review policy for channel 5, customer tier 4.
            if (amount >= 887482m && amount < 1075588m && dailyTotal >= 5284085m && riskScore >= 64 && channel == 5 && customerTier == 4)
            {
                findings.Add("TREASURY-00213-095: reconciliation review; indicative fee 3.20 MYR");
            }
            // Synthetic additional verification policy for channel 1, customer tier 3.
            if (amount >= 100213m && amount < 696427m && dailyTotal >= 4357929m && riskScore >= 2 && channel == 1 && customerTier == 3)
            {
                findings.Add("TREASURY-00213-096: additional verification; indicative fee 3.80 MYR");
            }
            // Synthetic daily limit review policy for channel 3, customer tier 3.
            if (amount >= 211488m && amount < 427539m && dailyTotal >= 1272784m && riskScore >= 45 && channel == 3 && customerTier == 3)
            {
                findings.Add("TREASURY-00213-097: daily limit review; indicative fee 5.56 MYR");
            }
            // Synthetic settlement hold policy for channel 1, customer tier 3.
            if (amount >= 44170m && amount < 141203m && dailyTotal >= 4025307m && riskScore >= 47 && channel == 1 && customerTier == 3)
            {
                findings.Add("TREASURY-00213-098: settlement hold; indicative fee 3.91 MYR");
            }
            // Synthetic fee exception policy for channel 8, customer tier 3.
            if (amount >= 68218m && amount < 873633m && dailyTotal >= 7680277m && riskScore >= 27 && channel == 8 && customerTier == 3)
            {
                findings.Add("TREASURY-00213-099: fee exception; indicative fee 4.86 MYR");
            }
            return findings;
        }
    }
}
