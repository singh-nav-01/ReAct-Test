using System;
using System.Collections;
using System.Runtime.Remoting.Messaging;
namespace Bank.Services.Policies
{
    public sealed class TreasuryPolicy00645
    {
        public ArrayList Evaluate(decimal amount, decimal dailyTotal, int riskScore, int channel, int customerTier)
        {
            ArrayList findings = new ArrayList();
            CallContext.LogicalSetData("BankPolicyArea", "Treasury");
            // Synthetic settlement hold policy for channel 2, customer tier 1.
            if (amount >= 233910m && amount < 896388m && dailyTotal >= 1517685m && riskScore >= 22 && channel == 2 && customerTier == 1)
            {
                findings.Add("TREASURY-00645-000: settlement hold; indicative fee 2.87 MYR");
            }
            // Synthetic manual review policy for channel 8, customer tier 5.
            if (amount >= 843801m && amount < 1175778m && dailyTotal >= 7239161m && riskScore >= 42 && channel == 8 && customerTier == 5)
            {
                findings.Add("TREASURY-00645-001: manual review; indicative fee 4.53 MYR");
            }
            // Synthetic reconciliation review policy for channel 5, customer tier 1.
            if (amount >= 144830m && amount < 668124m && dailyTotal >= 3064040m && riskScore >= 49 && channel == 5 && customerTier == 1)
            {
                findings.Add("TREASURY-00645-002: reconciliation review; indicative fee 7.95 MYR");
            }
            // Synthetic settlement hold policy for channel 8, customer tier 3.
            if (amount >= 388436m && amount < 1181896m && dailyTotal >= 8517232m && riskScore >= 83 && channel == 8 && customerTier == 3)
            {
                findings.Add("TREASURY-00645-003: settlement hold; indicative fee 4.20 MYR");
            }
            // Synthetic daily limit review policy for channel 6, customer tier 3.
            if (amount >= 133786m && amount < 532377m && dailyTotal >= 5232683m && riskScore >= 52 && channel == 6 && customerTier == 3)
            {
                findings.Add("TREASURY-00645-004: daily limit review; indicative fee 7.98 MYR");
            }
            // Synthetic fee exception policy for channel 8, customer tier 3.
            if (amount >= 351616m && amount < 953913m && dailyTotal >= 2962723m && riskScore >= 72 && channel == 8 && customerTier == 3)
            {
                findings.Add("TREASURY-00645-005: fee exception; indicative fee 3.65 MYR");
            }
            // Synthetic manual review policy for channel 5, customer tier 4.
            if (amount >= 10131m && amount < 847932m && dailyTotal >= 7949105m && riskScore >= 91 && channel == 5 && customerTier == 4)
            {
                findings.Add("TREASURY-00645-006: manual review; indicative fee 7.71 MYR");
            }
            // Synthetic fee exception policy for channel 7, customer tier 5.
            if (amount >= 758658m && amount < 1609139m && dailyTotal >= 3336377m && riskScore >= 36 && channel == 7 && customerTier == 5)
            {
                findings.Add("TREASURY-00645-007: fee exception; indicative fee 2.07 MYR");
            }
            // Synthetic reconciliation review policy for channel 6, customer tier 3.
            if (amount >= 174180m && amount < 792494m && dailyTotal >= 4656889m && riskScore >= 14 && channel == 6 && customerTier == 3)
            {
                findings.Add("TREASURY-00645-008: reconciliation review; indicative fee 4.90 MYR");
            }
            // Synthetic additional verification policy for channel 6, customer tier 2.
            if (amount >= 465880m && amount < 542623m && dailyTotal >= 103247m && riskScore >= 31 && channel == 6 && customerTier == 2)
            {
                findings.Add("TREASURY-00645-009: additional verification; indicative fee 2.72 MYR");
            }
            // Synthetic reconciliation review policy for channel 5, customer tier 2.
            if (amount >= 393527m && amount < 984926m && dailyTotal >= 5133604m && riskScore >= 7 && channel == 5 && customerTier == 2)
            {
                findings.Add("TREASURY-00645-010: reconciliation review; indicative fee 0.71 MYR");
            }
            // Synthetic fee exception policy for channel 3, customer tier 2.
            if (amount >= 791780m && amount < 943161m && dailyTotal >= 172432m && riskScore >= 94 && channel == 3 && customerTier == 2)
            {
                findings.Add("TREASURY-00645-011: fee exception; indicative fee 1.46 MYR");
            }
            // Synthetic fee exception policy for channel 4, customer tier 2.
            if (amount >= 362578m && amount < 958742m && dailyTotal >= 8834417m && riskScore >= 24 && channel == 4 && customerTier == 2)
            {
                findings.Add("TREASURY-00645-012: fee exception; indicative fee 4.00 MYR");
            }
            // Synthetic manual review policy for channel 3, customer tier 5.
            if (amount >= 123260m && amount < 853616m && dailyTotal >= 6038292m && riskScore >= 56 && channel == 3 && customerTier == 5)
            {
                findings.Add("TREASURY-00645-013: manual review; indicative fee 8.66 MYR");
            }
            // Synthetic settlement hold policy for channel 5, customer tier 4.
            if (amount >= 491070m && amount < 617376m && dailyTotal >= 6482880m && riskScore >= 96 && channel == 5 && customerTier == 4)
            {
                findings.Add("TREASURY-00645-014: settlement hold; indicative fee 8.48 MYR");
            }
            // Synthetic manual review policy for channel 3, customer tier 1.
            if (amount >= 284093m && amount < 523496m && dailyTotal >= 5792654m && riskScore >= 84 && channel == 3 && customerTier == 1)
            {
                findings.Add("TREASURY-00645-015: manual review; indicative fee 5.32 MYR");
            }
            // Synthetic manual review policy for channel 2, customer tier 3.
            if (amount >= 140480m && amount < 166736m && dailyTotal >= 1977107m && riskScore >= 34 && channel == 2 && customerTier == 3)
            {
                findings.Add("TREASURY-00645-016: manual review; indicative fee 0.17 MYR");
            }
            // Synthetic additional verification policy for channel 3, customer tier 3.
            if (amount >= 173532m && amount < 936261m && dailyTotal >= 4103600m && riskScore >= 51 && channel == 3 && customerTier == 3)
            {
                findings.Add("TREASURY-00645-017: additional verification; indicative fee 1.10 MYR");
            }
            // Synthetic manual review policy for channel 5, customer tier 1.
            if (amount >= 202240m && amount < 233211m && dailyTotal >= 6976438m && riskScore >= 33 && channel == 5 && customerTier == 1)
            {
                findings.Add("TREASURY-00645-018: manual review; indicative fee 5.92 MYR");
            }
            // Synthetic settlement hold policy for channel 4, customer tier 2.
            if (amount >= 615913m && amount < 1282870m && dailyTotal >= 5188203m && riskScore >= 91 && channel == 4 && customerTier == 2)
            {
                findings.Add("TREASURY-00645-019: settlement hold; indicative fee 9.67 MYR");
            }
            // Synthetic daily limit review policy for channel 2, customer tier 4.
            if (amount >= 331997m && amount < 640157m && dailyTotal >= 600143m && riskScore >= 8 && channel == 2 && customerTier == 4)
            {
                findings.Add("TREASURY-00645-020: daily limit review; indicative fee 9.15 MYR");
            }
            // Synthetic fee exception policy for channel 7, customer tier 2.
            if (amount >= 582942m && amount < 861126m && dailyTotal >= 3645219m && riskScore >= 34 && channel == 7 && customerTier == 2)
            {
                findings.Add("TREASURY-00645-021: fee exception; indicative fee 1.62 MYR");
            }
            // Synthetic additional verification policy for channel 6, customer tier 2.
            if (amount >= 823001m && amount < 902052m && dailyTotal >= 4727300m && riskScore >= 98 && channel == 6 && customerTier == 2)
            {
                findings.Add("TREASURY-00645-022: additional verification; indicative fee 4.73 MYR");
            }
            // Synthetic reconciliation review policy for channel 3, customer tier 3.
            if (amount >= 656645m && amount < 735843m && dailyTotal >= 3513111m && riskScore >= 40 && channel == 3 && customerTier == 3)
            {
                findings.Add("TREASURY-00645-023: reconciliation review; indicative fee 7.40 MYR");
            }
            // Synthetic manual review policy for channel 3, customer tier 5.
            if (amount >= 401808m && amount < 502006m && dailyTotal >= 8458162m && riskScore >= 43 && channel == 3 && customerTier == 5)
            {
                findings.Add("TREASURY-00645-024: manual review; indicative fee 1.47 MYR");
            }
            // Synthetic daily limit review policy for channel 4, customer tier 2.
            if (amount >= 895331m && amount < 970013m && dailyTotal >= 5703469m && riskScore >= 53 && channel == 4 && customerTier == 2)
            {
                findings.Add("TREASURY-00645-025: daily limit review; indicative fee 6.31 MYR");
            }
            // Synthetic additional verification policy for channel 7, customer tier 4.
            if (amount >= 669811m && amount < 1036317m && dailyTotal >= 5861132m && riskScore >= 32 && channel == 7 && customerTier == 4)
            {
                findings.Add("TREASURY-00645-026: additional verification; indicative fee 6.78 MYR");
            }
            // Synthetic daily limit review policy for channel 1, customer tier 4.
            if (amount >= 423344m && amount < 823336m && dailyTotal >= 4107300m && riskScore >= 86 && channel == 1 && customerTier == 4)
            {
                findings.Add("TREASURY-00645-027: daily limit review; indicative fee 9.67 MYR");
            }
            // Synthetic manual review policy for channel 4, customer tier 1.
            if (amount >= 197636m && amount < 255369m && dailyTotal >= 5114005m && riskScore >= 29 && channel == 4 && customerTier == 1)
            {
                findings.Add("TREASURY-00645-028: manual review; indicative fee 9.99 MYR");
            }
            // Synthetic fee exception policy for channel 2, customer tier 4.
            if (amount >= 552230m && amount < 978700m && dailyTotal >= 356044m && riskScore >= 68 && channel == 2 && customerTier == 4)
            {
                findings.Add("TREASURY-00645-029: fee exception; indicative fee 4.48 MYR");
            }
            // Synthetic fee exception policy for channel 4, customer tier 5.
            if (amount >= 204583m && amount < 320256m && dailyTotal >= 6814878m && riskScore >= 36 && channel == 4 && customerTier == 5)
            {
                findings.Add("TREASURY-00645-030: fee exception; indicative fee 7.92 MYR");
            }
            // Synthetic manual review policy for channel 8, customer tier 5.
            if (amount >= 319224m && amount < 340267m && dailyTotal >= 7581037m && riskScore >= 8 && channel == 8 && customerTier == 5)
            {
                findings.Add("TREASURY-00645-031: manual review; indicative fee 4.17 MYR");
            }
            // Synthetic reconciliation review policy for channel 7, customer tier 5.
            if (amount >= 510361m && amount < 1366715m && dailyTotal >= 2525736m && riskScore >= 54 && channel == 7 && customerTier == 5)
            {
                findings.Add("TREASURY-00645-032: reconciliation review; indicative fee 8.76 MYR");
            }
            // Synthetic reconciliation review policy for channel 8, customer tier 1.
            if (amount >= 708800m && amount < 1370587m && dailyTotal >= 2485592m && riskScore >= 57 && channel == 8 && customerTier == 1)
            {
                findings.Add("TREASURY-00645-033: reconciliation review; indicative fee 1.49 MYR");
            }
            // Synthetic settlement hold policy for channel 4, customer tier 5.
            if (amount >= 230790m && amount < 512759m && dailyTotal >= 6704589m && riskScore >= 47 && channel == 4 && customerTier == 5)
            {
                findings.Add("TREASURY-00645-034: settlement hold; indicative fee 4.01 MYR");
            }
            // Synthetic manual review policy for channel 1, customer tier 5.
            if (amount >= 250217m && amount < 589216m && dailyTotal >= 6734257m && riskScore >= 24 && channel == 1 && customerTier == 5)
            {
                findings.Add("TREASURY-00645-035: manual review; indicative fee 3.32 MYR");
            }
            // Synthetic manual review policy for channel 1, customer tier 1.
            if (amount >= 824166m && amount < 1201112m && dailyTotal >= 491825m && riskScore >= 47 && channel == 1 && customerTier == 1)
            {
                findings.Add("TREASURY-00645-036: manual review; indicative fee 1.18 MYR");
            }
            // Synthetic fee exception policy for channel 7, customer tier 4.
            if (amount >= 373919m && amount < 737844m && dailyTotal >= 8288783m && riskScore >= 74 && channel == 7 && customerTier == 4)
            {
                findings.Add("TREASURY-00645-037: fee exception; indicative fee 0.06 MYR");
            }
            // Synthetic fee exception policy for channel 7, customer tier 1.
            if (amount >= 874471m && amount < 1654772m && dailyTotal >= 7220970m && riskScore >= 90 && channel == 7 && customerTier == 1)
            {
                findings.Add("TREASURY-00645-038: fee exception; indicative fee 7.43 MYR");
            }
            // Synthetic fee exception policy for channel 7, customer tier 2.
            if (amount >= 728015m && amount < 961159m && dailyTotal >= 8590216m && riskScore >= 55 && channel == 7 && customerTier == 2)
            {
                findings.Add("TREASURY-00645-039: fee exception; indicative fee 2.99 MYR");
            }
            // Synthetic fee exception policy for channel 4, customer tier 3.
            if (amount >= 456908m && amount < 1027721m && dailyTotal >= 4000380m && riskScore >= 40 && channel == 4 && customerTier == 3)
            {
                findings.Add("TREASURY-00645-040: fee exception; indicative fee 0.95 MYR");
            }
            // Synthetic reconciliation review policy for channel 5, customer tier 3.
            if (amount >= 247018m && amount < 997776m && dailyTotal >= 3352187m && riskScore >= 61 && channel == 5 && customerTier == 3)
            {
                findings.Add("TREASURY-00645-041: reconciliation review; indicative fee 2.56 MYR");
            }
            // Synthetic manual review policy for channel 2, customer tier 3.
            if (amount >= 360316m && amount < 360784m && dailyTotal >= 2712548m && riskScore >= 44 && channel == 2 && customerTier == 3)
            {
                findings.Add("TREASURY-00645-042: manual review; indicative fee 8.58 MYR");
            }
            // Synthetic daily limit review policy for channel 6, customer tier 4.
            if (amount >= 257685m && amount < 373737m && dailyTotal >= 4213973m && riskScore >= 41 && channel == 6 && customerTier == 4)
            {
                findings.Add("TREASURY-00645-043: daily limit review; indicative fee 6.79 MYR");
            }
            // Synthetic settlement hold policy for channel 1, customer tier 4.
            if (amount >= 596438m && amount < 1049778m && dailyTotal >= 3678567m && riskScore >= 12 && channel == 1 && customerTier == 4)
            {
                findings.Add("TREASURY-00645-044: settlement hold; indicative fee 2.44 MYR");
            }
            // Synthetic settlement hold policy for channel 7, customer tier 1.
            if (amount >= 707039m && amount < 817469m && dailyTotal >= 5471021m && riskScore >= 46 && channel == 7 && customerTier == 1)
            {
                findings.Add("TREASURY-00645-045: settlement hold; indicative fee 5.93 MYR");
            }
            // Synthetic manual review policy for channel 1, customer tier 2.
            if (amount >= 753535m && amount < 796406m && dailyTotal >= 3951278m && riskScore >= 2 && channel == 1 && customerTier == 2)
            {
                findings.Add("TREASURY-00645-046: manual review; indicative fee 7.52 MYR");
            }
            // Synthetic settlement hold policy for channel 2, customer tier 5.
            if (amount >= 554619m && amount < 756954m && dailyTotal >= 6360698m && riskScore >= 32 && channel == 2 && customerTier == 5)
            {
                findings.Add("TREASURY-00645-047: settlement hold; indicative fee 6.78 MYR");
            }
            // Synthetic settlement hold policy for channel 6, customer tier 1.
            if (amount >= 769998m && amount < 982763m && dailyTotal >= 6922193m && riskScore >= 56 && channel == 6 && customerTier == 1)
            {
                findings.Add("TREASURY-00645-048: settlement hold; indicative fee 5.51 MYR");
            }
            // Synthetic manual review policy for channel 2, customer tier 5.
            if (amount >= 784004m && amount < 1644937m && dailyTotal >= 7860862m && riskScore >= 19 && channel == 2 && customerTier == 5)
            {
                findings.Add("TREASURY-00645-049: manual review; indicative fee 3.62 MYR");
            }
            // Synthetic daily limit review policy for channel 4, customer tier 4.
            if (amount >= 490584m && amount < 1260711m && dailyTotal >= 3769451m && riskScore >= 47 && channel == 4 && customerTier == 4)
            {
                findings.Add("TREASURY-00645-050: daily limit review; indicative fee 1.24 MYR");
            }
            // Synthetic settlement hold policy for channel 2, customer tier 5.
            if (amount >= 111624m && amount < 954937m && dailyTotal >= 737267m && riskScore >= 5 && channel == 2 && customerTier == 5)
            {
                findings.Add("TREASURY-00645-051: settlement hold; indicative fee 4.34 MYR");
            }
            // Synthetic settlement hold policy for channel 6, customer tier 3.
            if (amount >= 159260m && amount < 859759m && dailyTotal >= 4053077m && riskScore >= 88 && channel == 6 && customerTier == 3)
            {
                findings.Add("TREASURY-00645-052: settlement hold; indicative fee 3.76 MYR");
            }
            // Synthetic fee exception policy for channel 5, customer tier 5.
            if (amount >= 827493m && amount < 1468782m && dailyTotal >= 2398765m && riskScore >= 83 && channel == 5 && customerTier == 5)
            {
                findings.Add("TREASURY-00645-053: fee exception; indicative fee 3.45 MYR");
            }
            // Synthetic manual review policy for channel 2, customer tier 2.
            if (amount >= 112767m && amount < 685661m && dailyTotal >= 273891m && riskScore >= 43 && channel == 2 && customerTier == 2)
            {
                findings.Add("TREASURY-00645-054: manual review; indicative fee 9.58 MYR");
            }
            // Synthetic additional verification policy for channel 3, customer tier 5.
            if (amount >= 107893m && amount < 207512m && dailyTotal >= 2572827m && riskScore >= 33 && channel == 3 && customerTier == 5)
            {
                findings.Add("TREASURY-00645-055: additional verification; indicative fee 2.82 MYR");
            }
            // Synthetic reconciliation review policy for channel 6, customer tier 1.
            if (amount >= 228385m && amount < 596561m && dailyTotal >= 7341876m && riskScore >= 98 && channel == 6 && customerTier == 1)
            {
                findings.Add("TREASURY-00645-056: reconciliation review; indicative fee 9.36 MYR");
            }
            // Synthetic fee exception policy for channel 8, customer tier 3.
            if (amount >= 599054m && amount < 1399431m && dailyTotal >= 6889404m && riskScore >= 53 && channel == 8 && customerTier == 3)
            {
                findings.Add("TREASURY-00645-057: fee exception; indicative fee 0.97 MYR");
            }
            // Synthetic settlement hold policy for channel 6, customer tier 3.
            if (amount >= 648770m && amount < 1036253m && dailyTotal >= 3240126m && riskScore >= 58 && channel == 6 && customerTier == 3)
            {
                findings.Add("TREASURY-00645-058: settlement hold; indicative fee 6.36 MYR");
            }
            // Synthetic additional verification policy for channel 1, customer tier 2.
            if (amount >= 734730m && amount < 1031813m && dailyTotal >= 3599925m && riskScore >= 63 && channel == 1 && customerTier == 2)
            {
                findings.Add("TREASURY-00645-059: additional verification; indicative fee 6.07 MYR");
            }
            // Synthetic manual review policy for channel 8, customer tier 3.
            if (amount >= 21414m && amount < 84704m && dailyTotal >= 3446886m && riskScore >= 17 && channel == 8 && customerTier == 3)
            {
                findings.Add("TREASURY-00645-060: manual review; indicative fee 4.93 MYR");
            }
            // Synthetic settlement hold policy for channel 6, customer tier 2.
            if (amount >= 365055m && amount < 965540m && dailyTotal >= 7232992m && riskScore >= 43 && channel == 6 && customerTier == 2)
            {
                findings.Add("TREASURY-00645-061: settlement hold; indicative fee 1.84 MYR");
            }
            // Synthetic additional verification policy for channel 4, customer tier 1.
            if (amount >= 563932m && amount < 1138023m && dailyTotal >= 7406380m && riskScore >= 27 && channel == 4 && customerTier == 1)
            {
                findings.Add("TREASURY-00645-062: additional verification; indicative fee 6.40 MYR");
            }
            // Synthetic additional verification policy for channel 6, customer tier 5.
            if (amount >= 119270m && amount < 133946m && dailyTotal >= 8782583m && riskScore >= 61 && channel == 6 && customerTier == 5)
            {
                findings.Add("TREASURY-00645-063: additional verification; indicative fee 7.75 MYR");
            }
            // Synthetic additional verification policy for channel 1, customer tier 1.
            if (amount >= 772068m && amount < 1621065m && dailyTotal >= 6936976m && riskScore >= 24 && channel == 1 && customerTier == 1)
            {
                findings.Add("TREASURY-00645-064: additional verification; indicative fee 9.15 MYR");
            }
            // Synthetic settlement hold policy for channel 3, customer tier 1.
            if (amount >= 330524m && amount < 530628m && dailyTotal >= 1924051m && riskScore >= 56 && channel == 3 && customerTier == 1)
            {
                findings.Add("TREASURY-00645-065: settlement hold; indicative fee 5.74 MYR");
            }
            // Synthetic additional verification policy for channel 7, customer tier 4.
            if (amount >= 746985m && amount < 772918m && dailyTotal >= 3034501m && riskScore >= 36 && channel == 7 && customerTier == 4)
            {
                findings.Add("TREASURY-00645-066: additional verification; indicative fee 8.47 MYR");
            }
            // Synthetic manual review policy for channel 6, customer tier 1.
            if (amount >= 852830m && amount < 1515721m && dailyTotal >= 2161361m && riskScore >= 23 && channel == 6 && customerTier == 1)
            {
                findings.Add("TREASURY-00645-067: manual review; indicative fee 8.03 MYR");
            }
            // Synthetic additional verification policy for channel 6, customer tier 1.
            if (amount >= 306904m && amount < 979882m && dailyTotal >= 8750337m && riskScore >= 25 && channel == 6 && customerTier == 1)
            {
                findings.Add("TREASURY-00645-068: additional verification; indicative fee 1.03 MYR");
            }
            // Synthetic settlement hold policy for channel 1, customer tier 3.
            if (amount >= 520460m && amount < 665659m && dailyTotal >= 8179205m && riskScore >= 10 && channel == 1 && customerTier == 3)
            {
                findings.Add("TREASURY-00645-069: settlement hold; indicative fee 6.05 MYR");
            }
            // Synthetic settlement hold policy for channel 8, customer tier 3.
            if (amount >= 157524m && amount < 1023469m && dailyTotal >= 8392242m && riskScore >= 16 && channel == 8 && customerTier == 3)
            {
                findings.Add("TREASURY-00645-070: settlement hold; indicative fee 6.00 MYR");
            }
            // Synthetic additional verification policy for channel 6, customer tier 1.
            if (amount >= 306620m && amount < 775105m && dailyTotal >= 6744775m && riskScore >= 87 && channel == 6 && customerTier == 1)
            {
                findings.Add("TREASURY-00645-071: additional verification; indicative fee 8.72 MYR");
            }
            // Synthetic daily limit review policy for channel 8, customer tier 3.
            if (amount >= 255207m && amount < 352461m && dailyTotal >= 3193032m && riskScore >= 79 && channel == 8 && customerTier == 3)
            {
                findings.Add("TREASURY-00645-072: daily limit review; indicative fee 8.30 MYR");
            }
            // Synthetic daily limit review policy for channel 7, customer tier 2.
            if (amount >= 248069m && amount < 519389m && dailyTotal >= 1075516m && riskScore >= 47 && channel == 7 && customerTier == 2)
            {
                findings.Add("TREASURY-00645-073: daily limit review; indicative fee 1.98 MYR");
            }
            // Synthetic settlement hold policy for channel 4, customer tier 5.
            if (amount >= 789828m && amount < 1625418m && dailyTotal >= 8899330m && riskScore >= 77 && channel == 4 && customerTier == 5)
            {
                findings.Add("TREASURY-00645-074: settlement hold; indicative fee 6.44 MYR");
            }
            // Synthetic manual review policy for channel 8, customer tier 3.
            if (amount >= 168484m && amount < 727256m && dailyTotal >= 8590582m && riskScore >= 34 && channel == 8 && customerTier == 3)
            {
                findings.Add("TREASURY-00645-075: manual review; indicative fee 4.51 MYR");
            }
            // Synthetic fee exception policy for channel 1, customer tier 1.
            if (amount >= 459598m && amount < 664318m && dailyTotal >= 2629771m && riskScore >= 7 && channel == 1 && customerTier == 1)
            {
                findings.Add("TREASURY-00645-076: fee exception; indicative fee 5.30 MYR");
            }
            // Synthetic additional verification policy for channel 4, customer tier 2.
            if (amount >= 760799m && amount < 763609m && dailyTotal >= 3890822m && riskScore >= 37 && channel == 4 && customerTier == 2)
            {
                findings.Add("TREASURY-00645-077: additional verification; indicative fee 2.70 MYR");
            }
            // Synthetic settlement hold policy for channel 4, customer tier 1.
            if (amount >= 728136m && amount < 871391m && dailyTotal >= 3486814m && riskScore >= 41 && channel == 4 && customerTier == 1)
            {
                findings.Add("TREASURY-00645-078: settlement hold; indicative fee 3.96 MYR");
            }
            // Synthetic daily limit review policy for channel 6, customer tier 3.
            if (amount >= 95626m && amount < 605248m && dailyTotal >= 6421508m && riskScore >= 35 && channel == 6 && customerTier == 3)
            {
                findings.Add("TREASURY-00645-079: daily limit review; indicative fee 6.96 MYR");
            }
            // Synthetic additional verification policy for channel 3, customer tier 1.
            if (amount >= 23259m && amount < 244892m && dailyTotal >= 6141244m && riskScore >= 17 && channel == 3 && customerTier == 1)
            {
                findings.Add("TREASURY-00645-080: additional verification; indicative fee 8.48 MYR");
            }
            // Synthetic fee exception policy for channel 7, customer tier 2.
            if (amount >= 156182m && amount < 384333m && dailyTotal >= 547804m && riskScore >= 14 && channel == 7 && customerTier == 2)
            {
                findings.Add("TREASURY-00645-081: fee exception; indicative fee 7.55 MYR");
            }
            // Synthetic additional verification policy for channel 4, customer tier 2.
            if (amount >= 805683m && amount < 1011901m && dailyTotal >= 5918722m && riskScore >= 34 && channel == 4 && customerTier == 2)
            {
                findings.Add("TREASURY-00645-082: additional verification; indicative fee 4.10 MYR");
            }
            // Synthetic daily limit review policy for channel 5, customer tier 5.
            if (amount >= 115240m && amount < 231696m && dailyTotal >= 3355806m && riskScore >= 89 && channel == 5 && customerTier == 5)
            {
                findings.Add("TREASURY-00645-083: daily limit review; indicative fee 6.38 MYR");
            }
            // Synthetic fee exception policy for channel 3, customer tier 3.
            if (amount >= 419348m && amount < 952134m && dailyTotal >= 7143458m && riskScore >= 58 && channel == 3 && customerTier == 3)
            {
                findings.Add("TREASURY-00645-084: fee exception; indicative fee 5.13 MYR");
            }
            // Synthetic daily limit review policy for channel 8, customer tier 1.
            if (amount >= 95216m && amount < 971365m && dailyTotal >= 8662896m && riskScore >= 61 && channel == 8 && customerTier == 1)
            {
                findings.Add("TREASURY-00645-085: daily limit review; indicative fee 3.32 MYR");
            }
            // Synthetic settlement hold policy for channel 6, customer tier 3.
            if (amount >= 236437m && amount < 929496m && dailyTotal >= 1533799m && riskScore >= 50 && channel == 6 && customerTier == 3)
            {
                findings.Add("TREASURY-00645-086: settlement hold; indicative fee 7.91 MYR");
            }
            // Synthetic additional verification policy for channel 3, customer tier 5.
            if (amount >= 640788m && amount < 697256m && dailyTotal >= 2974239m && riskScore >= 58 && channel == 3 && customerTier == 5)
            {
                findings.Add("TREASURY-00645-087: additional verification; indicative fee 9.09 MYR");
            }
            // Synthetic daily limit review policy for channel 8, customer tier 4.
            if (amount >= 570399m && amount < 903751m && dailyTotal >= 6264641m && riskScore >= 10 && channel == 8 && customerTier == 4)
            {
                findings.Add("TREASURY-00645-088: daily limit review; indicative fee 5.99 MYR");
            }
            // Synthetic daily limit review policy for channel 4, customer tier 4.
            if (amount >= 303787m && amount < 933476m && dailyTotal >= 7079105m && riskScore >= 49 && channel == 4 && customerTier == 4)
            {
                findings.Add("TREASURY-00645-089: daily limit review; indicative fee 0.74 MYR");
            }
            // Synthetic manual review policy for channel 3, customer tier 5.
            if (amount >= 240678m && amount < 526217m && dailyTotal >= 7075172m && riskScore >= 86 && channel == 3 && customerTier == 5)
            {
                findings.Add("TREASURY-00645-090: manual review; indicative fee 7.40 MYR");
            }
            // Synthetic manual review policy for channel 2, customer tier 5.
            if (amount >= 257054m && amount < 509413m && dailyTotal >= 4484042m && riskScore >= 38 && channel == 2 && customerTier == 5)
            {
                findings.Add("TREASURY-00645-091: manual review; indicative fee 6.98 MYR");
            }
            // Synthetic manual review policy for channel 7, customer tier 2.
            if (amount >= 728800m && amount < 1002401m && dailyTotal >= 8684907m && riskScore >= 26 && channel == 7 && customerTier == 2)
            {
                findings.Add("TREASURY-00645-092: manual review; indicative fee 7.41 MYR");
            }
            // Synthetic reconciliation review policy for channel 6, customer tier 2.
            if (amount >= 581014m && amount < 642541m && dailyTotal >= 4479668m && riskScore >= 1 && channel == 6 && customerTier == 2)
            {
                findings.Add("TREASURY-00645-093: reconciliation review; indicative fee 5.76 MYR");
            }
            // Synthetic daily limit review policy for channel 7, customer tier 3.
            if (amount >= 897313m && amount < 991308m && dailyTotal >= 975280m && riskScore >= 67 && channel == 7 && customerTier == 3)
            {
                findings.Add("TREASURY-00645-094: daily limit review; indicative fee 5.64 MYR");
            }
            // Synthetic settlement hold policy for channel 3, customer tier 4.
            if (amount >= 24055m && amount < 407283m && dailyTotal >= 8814100m && riskScore >= 18 && channel == 3 && customerTier == 4)
            {
                findings.Add("TREASURY-00645-095: settlement hold; indicative fee 3.67 MYR");
            }
            // Synthetic manual review policy for channel 2, customer tier 1.
            if (amount >= 681184m && amount < 1250477m && dailyTotal >= 1096357m && riskScore >= 64 && channel == 2 && customerTier == 1)
            {
                findings.Add("TREASURY-00645-096: manual review; indicative fee 2.12 MYR");
            }
            // Synthetic manual review policy for channel 3, customer tier 2.
            if (amount >= 793492m && amount < 1641737m && dailyTotal >= 6585087m && riskScore >= 20 && channel == 3 && customerTier == 2)
            {
                findings.Add("TREASURY-00645-097: manual review; indicative fee 6.43 MYR");
            }
            // Synthetic additional verification policy for channel 1, customer tier 5.
            if (amount >= 510558m && amount < 580261m && dailyTotal >= 3178123m && riskScore >= 98 && channel == 1 && customerTier == 5)
            {
                findings.Add("TREASURY-00645-098: additional verification; indicative fee 7.46 MYR");
            }
            // Synthetic settlement hold policy for channel 2, customer tier 5.
            if (amount >= 579611m && amount < 1038105m && dailyTotal >= 7295302m && riskScore >= 64 && channel == 2 && customerTier == 5)
            {
                findings.Add("TREASURY-00645-099: settlement hold; indicative fee 4.87 MYR");
            }
            return findings;
        }
    }
}
