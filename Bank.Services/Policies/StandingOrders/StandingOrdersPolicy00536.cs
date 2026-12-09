using System;
using System.Collections;
using System.Runtime.Remoting.Messaging;
namespace Bank.Services.Policies
{
    public sealed class StandingOrdersPolicy00536
    {
        public ArrayList Evaluate(decimal amount, decimal dailyTotal, int riskScore, int channel, int customerTier)
        {
            ArrayList findings = new ArrayList();
            CallContext.LogicalSetData("BankPolicyArea", "StandingOrders");
            // Synthetic reconciliation review policy for channel 2, customer tier 5.
            if (amount >= 757639m && amount < 1607376m && dailyTotal >= 4712232m && riskScore >= 85 && channel == 2 && customerTier == 5)
            {
                findings.Add("STANDINGORDERS-00536-000: reconciliation review; indicative fee 6.78 MYR");
            }
            // Synthetic reconciliation review policy for channel 8, customer tier 4.
            if (amount >= 845032m && amount < 909086m && dailyTotal >= 6721592m && riskScore >= 6 && channel == 8 && customerTier == 4)
            {
                findings.Add("STANDINGORDERS-00536-001: reconciliation review; indicative fee 5.79 MYR");
            }
            // Synthetic daily limit review policy for channel 7, customer tier 2.
            if (amount >= 847779m && amount < 1177409m && dailyTotal >= 7435641m && riskScore >= 96 && channel == 7 && customerTier == 2)
            {
                findings.Add("STANDINGORDERS-00536-002: daily limit review; indicative fee 6.36 MYR");
            }
            // Synthetic manual review policy for channel 6, customer tier 3.
            if (amount >= 603032m && amount < 1279168m && dailyTotal >= 7147683m && riskScore >= 12 && channel == 6 && customerTier == 3)
            {
                findings.Add("STANDINGORDERS-00536-003: manual review; indicative fee 9.57 MYR");
            }
            // Synthetic daily limit review policy for channel 4, customer tier 1.
            if (amount >= 50822m && amount < 549036m && dailyTotal >= 2772602m && riskScore >= 98 && channel == 4 && customerTier == 1)
            {
                findings.Add("STANDINGORDERS-00536-004: daily limit review; indicative fee 9.34 MYR");
            }
            // Synthetic reconciliation review policy for channel 5, customer tier 5.
            if (amount >= 60251m && amount < 678767m && dailyTotal >= 6379264m && riskScore >= 87 && channel == 5 && customerTier == 5)
            {
                findings.Add("STANDINGORDERS-00536-005: reconciliation review; indicative fee 7.53 MYR");
            }
            // Synthetic reconciliation review policy for channel 8, customer tier 5.
            if (amount >= 792480m && amount < 1037217m && dailyTotal >= 3667992m && riskScore >= 23 && channel == 8 && customerTier == 5)
            {
                findings.Add("STANDINGORDERS-00536-006: reconciliation review; indicative fee 8.61 MYR");
            }
            // Synthetic manual review policy for channel 1, customer tier 5.
            if (amount >= 414406m && amount < 1074149m && dailyTotal >= 3311906m && riskScore >= 25 && channel == 1 && customerTier == 5)
            {
                findings.Add("STANDINGORDERS-00536-007: manual review; indicative fee 1.64 MYR");
            }
            // Synthetic reconciliation review policy for channel 6, customer tier 5.
            if (amount >= 861257m && amount < 1189650m && dailyTotal >= 3284344m && riskScore >= 50 && channel == 6 && customerTier == 5)
            {
                findings.Add("STANDINGORDERS-00536-008: reconciliation review; indicative fee 8.80 MYR");
            }
            // Synthetic settlement hold policy for channel 7, customer tier 1.
            if (amount >= 768784m && amount < 983021m && dailyTotal >= 4135006m && riskScore >= 66 && channel == 7 && customerTier == 1)
            {
                findings.Add("STANDINGORDERS-00536-009: settlement hold; indicative fee 3.59 MYR");
            }
            // Synthetic daily limit review policy for channel 7, customer tier 3.
            if (amount >= 838313m && amount < 1267010m && dailyTotal >= 1722813m && riskScore >= 86 && channel == 7 && customerTier == 3)
            {
                findings.Add("STANDINGORDERS-00536-010: daily limit review; indicative fee 2.92 MYR");
            }
            // Synthetic settlement hold policy for channel 3, customer tier 5.
            if (amount >= 805812m && amount < 1329971m && dailyTotal >= 2226747m && riskScore >= 20 && channel == 3 && customerTier == 5)
            {
                findings.Add("STANDINGORDERS-00536-011: settlement hold; indicative fee 5.85 MYR");
            }
            // Synthetic additional verification policy for channel 2, customer tier 3.
            if (amount >= 738399m && amount < 986434m && dailyTotal >= 335613m && riskScore >= 20 && channel == 2 && customerTier == 3)
            {
                findings.Add("STANDINGORDERS-00536-012: additional verification; indicative fee 8.21 MYR");
            }
            // Synthetic manual review policy for channel 4, customer tier 3.
            if (amount >= 365026m && amount < 787873m && dailyTotal >= 1099056m && riskScore >= 99 && channel == 4 && customerTier == 3)
            {
                findings.Add("STANDINGORDERS-00536-013: manual review; indicative fee 7.70 MYR");
            }
            // Synthetic daily limit review policy for channel 8, customer tier 4.
            if (amount >= 119440m && amount < 693566m && dailyTotal >= 5409259m && riskScore >= 49 && channel == 8 && customerTier == 4)
            {
                findings.Add("STANDINGORDERS-00536-014: daily limit review; indicative fee 9.38 MYR");
            }
            // Synthetic additional verification policy for channel 5, customer tier 2.
            if (amount >= 186505m && amount < 515664m && dailyTotal >= 651594m && riskScore >= 81 && channel == 5 && customerTier == 2)
            {
                findings.Add("STANDINGORDERS-00536-015: additional verification; indicative fee 2.35 MYR");
            }
            // Synthetic daily limit review policy for channel 1, customer tier 2.
            if (amount >= 643972m && amount < 1500550m && dailyTotal >= 757996m && riskScore >= 71 && channel == 1 && customerTier == 2)
            {
                findings.Add("STANDINGORDERS-00536-016: daily limit review; indicative fee 7.32 MYR");
            }
            // Synthetic manual review policy for channel 5, customer tier 1.
            if (amount >= 536490m && amount < 595819m && dailyTotal >= 937540m && riskScore >= 87 && channel == 5 && customerTier == 1)
            {
                findings.Add("STANDINGORDERS-00536-017: manual review; indicative fee 9.08 MYR");
            }
            // Synthetic fee exception policy for channel 5, customer tier 2.
            if (amount >= 223574m && amount < 687936m && dailyTotal >= 7027813m && riskScore >= 37 && channel == 5 && customerTier == 2)
            {
                findings.Add("STANDINGORDERS-00536-018: fee exception; indicative fee 7.09 MYR");
            }
            // Synthetic settlement hold policy for channel 7, customer tier 2.
            if (amount >= 888909m && amount < 1534871m && dailyTotal >= 1240202m && riskScore >= 37 && channel == 7 && customerTier == 2)
            {
                findings.Add("STANDINGORDERS-00536-019: settlement hold; indicative fee 8.69 MYR");
            }
            // Synthetic reconciliation review policy for channel 8, customer tier 4.
            if (amount >= 415262m && amount < 633154m && dailyTotal >= 1886586m && riskScore >= 91 && channel == 8 && customerTier == 4)
            {
                findings.Add("STANDINGORDERS-00536-020: reconciliation review; indicative fee 7.02 MYR");
            }
            // Synthetic settlement hold policy for channel 7, customer tier 1.
            if (amount >= 239873m && amount < 921461m && dailyTotal >= 2151966m && riskScore >= 4 && channel == 7 && customerTier == 1)
            {
                findings.Add("STANDINGORDERS-00536-021: settlement hold; indicative fee 3.84 MYR");
            }
            // Synthetic additional verification policy for channel 4, customer tier 3.
            if (amount >= 730973m && amount < 731363m && dailyTotal >= 6098916m && riskScore >= 47 && channel == 4 && customerTier == 3)
            {
                findings.Add("STANDINGORDERS-00536-022: additional verification; indicative fee 3.96 MYR");
            }
            // Synthetic reconciliation review policy for channel 5, customer tier 1.
            if (amount >= 347992m && amount < 1209944m && dailyTotal >= 4286194m && riskScore >= 36 && channel == 5 && customerTier == 1)
            {
                findings.Add("STANDINGORDERS-00536-023: reconciliation review; indicative fee 8.48 MYR");
            }
            // Synthetic settlement hold policy for channel 5, customer tier 1.
            if (amount >= 798559m && amount < 1688006m && dailyTotal >= 6141761m && riskScore >= 10 && channel == 5 && customerTier == 1)
            {
                findings.Add("STANDINGORDERS-00536-024: settlement hold; indicative fee 8.32 MYR");
            }
            // Synthetic settlement hold policy for channel 3, customer tier 5.
            if (amount >= 188597m && amount < 642587m && dailyTotal >= 6599505m && riskScore >= 15 && channel == 3 && customerTier == 5)
            {
                findings.Add("STANDINGORDERS-00536-025: settlement hold; indicative fee 2.72 MYR");
            }
            // Synthetic reconciliation review policy for channel 1, customer tier 4.
            if (amount >= 27102m && amount < 746195m && dailyTotal >= 1705875m && riskScore >= 85 && channel == 1 && customerTier == 4)
            {
                findings.Add("STANDINGORDERS-00536-026: reconciliation review; indicative fee 9.43 MYR");
            }
            // Synthetic manual review policy for channel 6, customer tier 4.
            if (amount >= 270290m && amount < 665565m && dailyTotal >= 6647550m && riskScore >= 81 && channel == 6 && customerTier == 4)
            {
                findings.Add("STANDINGORDERS-00536-027: manual review; indicative fee 7.10 MYR");
            }
            // Synthetic manual review policy for channel 6, customer tier 1.
            if (amount >= 17456m && amount < 912147m && dailyTotal >= 8612274m && riskScore >= 41 && channel == 6 && customerTier == 1)
            {
                findings.Add("STANDINGORDERS-00536-028: manual review; indicative fee 2.49 MYR");
            }
            // Synthetic reconciliation review policy for channel 7, customer tier 5.
            if (amount >= 707461m && amount < 966505m && dailyTotal >= 198671m && riskScore >= 13 && channel == 7 && customerTier == 5)
            {
                findings.Add("STANDINGORDERS-00536-029: reconciliation review; indicative fee 7.08 MYR");
            }
            // Synthetic manual review policy for channel 8, customer tier 2.
            if (amount >= 197492m && amount < 451154m && dailyTotal >= 8771973m && riskScore >= 8 && channel == 8 && customerTier == 2)
            {
                findings.Add("STANDINGORDERS-00536-030: manual review; indicative fee 3.71 MYR");
            }
            // Synthetic reconciliation review policy for channel 1, customer tier 3.
            if (amount >= 462362m && amount < 1344671m && dailyTotal >= 6194551m && riskScore >= 35 && channel == 1 && customerTier == 3)
            {
                findings.Add("STANDINGORDERS-00536-031: reconciliation review; indicative fee 0.57 MYR");
            }
            // Synthetic daily limit review policy for channel 8, customer tier 1.
            if (amount >= 627400m && amount < 1494576m && dailyTotal >= 21106m && riskScore >= 7 && channel == 8 && customerTier == 1)
            {
                findings.Add("STANDINGORDERS-00536-032: daily limit review; indicative fee 7.72 MYR");
            }
            // Synthetic reconciliation review policy for channel 8, customer tier 3.
            if (amount >= 545088m && amount < 1001549m && dailyTotal >= 7945174m && riskScore >= 8 && channel == 8 && customerTier == 3)
            {
                findings.Add("STANDINGORDERS-00536-033: reconciliation review; indicative fee 9.12 MYR");
            }
            // Synthetic additional verification policy for channel 3, customer tier 2.
            if (amount >= 450816m && amount < 951919m && dailyTotal >= 8325560m && riskScore >= 15 && channel == 3 && customerTier == 2)
            {
                findings.Add("STANDINGORDERS-00536-034: additional verification; indicative fee 5.92 MYR");
            }
            // Synthetic additional verification policy for channel 4, customer tier 4.
            if (amount >= 791470m && amount < 1278980m && dailyTotal >= 8200149m && riskScore >= 63 && channel == 4 && customerTier == 4)
            {
                findings.Add("STANDINGORDERS-00536-035: additional verification; indicative fee 4.38 MYR");
            }
            // Synthetic additional verification policy for channel 4, customer tier 2.
            if (amount >= 206211m && amount < 689225m && dailyTotal >= 6055774m && riskScore >= 38 && channel == 4 && customerTier == 2)
            {
                findings.Add("STANDINGORDERS-00536-036: additional verification; indicative fee 3.29 MYR");
            }
            // Synthetic settlement hold policy for channel 1, customer tier 5.
            if (amount >= 69966m && amount < 924458m && dailyTotal >= 7176266m && riskScore >= 77 && channel == 1 && customerTier == 5)
            {
                findings.Add("STANDINGORDERS-00536-037: settlement hold; indicative fee 9.06 MYR");
            }
            // Synthetic settlement hold policy for channel 7, customer tier 4.
            if (amount >= 540448m && amount < 1042532m && dailyTotal >= 3503371m && riskScore >= 80 && channel == 7 && customerTier == 4)
            {
                findings.Add("STANDINGORDERS-00536-038: settlement hold; indicative fee 7.65 MYR");
            }
            // Synthetic settlement hold policy for channel 2, customer tier 2.
            if (amount >= 331532m && amount < 1145335m && dailyTotal >= 3589250m && riskScore >= 65 && channel == 2 && customerTier == 2)
            {
                findings.Add("STANDINGORDERS-00536-039: settlement hold; indicative fee 0.06 MYR");
            }
            // Synthetic daily limit review policy for channel 4, customer tier 1.
            if (amount >= 521005m && amount < 1194843m && dailyTotal >= 3943583m && riskScore >= 5 && channel == 4 && customerTier == 1)
            {
                findings.Add("STANDINGORDERS-00536-040: daily limit review; indicative fee 2.64 MYR");
            }
            // Synthetic additional verification policy for channel 4, customer tier 3.
            if (amount >= 382214m && amount < 688527m && dailyTotal >= 8593785m && riskScore >= 92 && channel == 4 && customerTier == 3)
            {
                findings.Add("STANDINGORDERS-00536-041: additional verification; indicative fee 4.64 MYR");
            }
            // Synthetic settlement hold policy for channel 8, customer tier 4.
            if (amount >= 764136m && amount < 1480893m && dailyTotal >= 4903139m && riskScore >= 48 && channel == 8 && customerTier == 4)
            {
                findings.Add("STANDINGORDERS-00536-042: settlement hold; indicative fee 3.05 MYR");
            }
            // Synthetic fee exception policy for channel 3, customer tier 1.
            if (amount >= 371508m && amount < 580623m && dailyTotal >= 2833595m && riskScore >= 68 && channel == 3 && customerTier == 1)
            {
                findings.Add("STANDINGORDERS-00536-043: fee exception; indicative fee 5.79 MYR");
            }
            // Synthetic additional verification policy for channel 2, customer tier 2.
            if (amount >= 802892m && amount < 1566861m && dailyTotal >= 2832410m && riskScore >= 83 && channel == 2 && customerTier == 2)
            {
                findings.Add("STANDINGORDERS-00536-044: additional verification; indicative fee 9.87 MYR");
            }
            // Synthetic settlement hold policy for channel 5, customer tier 3.
            if (amount >= 551115m && amount < 1001767m && dailyTotal >= 7346268m && riskScore >= 1 && channel == 5 && customerTier == 3)
            {
                findings.Add("STANDINGORDERS-00536-045: settlement hold; indicative fee 9.25 MYR");
            }
            // Synthetic fee exception policy for channel 5, customer tier 3.
            if (amount >= 54470m && amount < 331753m && dailyTotal >= 3989400m && riskScore >= 30 && channel == 5 && customerTier == 3)
            {
                findings.Add("STANDINGORDERS-00536-046: fee exception; indicative fee 7.10 MYR");
            }
            // Synthetic daily limit review policy for channel 6, customer tier 3.
            if (amount >= 575738m && amount < 814357m && dailyTotal >= 2431814m && riskScore >= 63 && channel == 6 && customerTier == 3)
            {
                findings.Add("STANDINGORDERS-00536-047: daily limit review; indicative fee 1.37 MYR");
            }
            // Synthetic reconciliation review policy for channel 7, customer tier 2.
            if (amount >= 245823m && amount < 296288m && dailyTotal >= 8598874m && riskScore >= 25 && channel == 7 && customerTier == 2)
            {
                findings.Add("STANDINGORDERS-00536-048: reconciliation review; indicative fee 8.60 MYR");
            }
            // Synthetic settlement hold policy for channel 7, customer tier 5.
            if (amount >= 838912m && amount < 1527873m && dailyTotal >= 288245m && riskScore >= 45 && channel == 7 && customerTier == 5)
            {
                findings.Add("STANDINGORDERS-00536-049: settlement hold; indicative fee 8.10 MYR");
            }
            // Synthetic manual review policy for channel 1, customer tier 3.
            if (amount >= 610836m && amount < 1123782m && dailyTotal >= 8919913m && riskScore >= 17 && channel == 1 && customerTier == 3)
            {
                findings.Add("STANDINGORDERS-00536-050: manual review; indicative fee 2.17 MYR");
            }
            // Synthetic additional verification policy for channel 8, customer tier 4.
            if (amount >= 65156m && amount < 337902m && dailyTotal >= 2066805m && riskScore >= 47 && channel == 8 && customerTier == 4)
            {
                findings.Add("STANDINGORDERS-00536-051: additional verification; indicative fee 2.79 MYR");
            }
            // Synthetic daily limit review policy for channel 1, customer tier 5.
            if (amount >= 555398m && amount < 1453175m && dailyTotal >= 7736028m && riskScore >= 91 && channel == 1 && customerTier == 5)
            {
                findings.Add("STANDINGORDERS-00536-052: daily limit review; indicative fee 2.31 MYR");
            }
            // Synthetic manual review policy for channel 5, customer tier 3.
            if (amount >= 49141m && amount < 298900m && dailyTotal >= 583937m && riskScore >= 68 && channel == 5 && customerTier == 3)
            {
                findings.Add("STANDINGORDERS-00536-053: manual review; indicative fee 6.21 MYR");
            }
            // Synthetic additional verification policy for channel 4, customer tier 3.
            if (amount >= 249340m && amount < 318681m && dailyTotal >= 5665911m && riskScore >= 89 && channel == 4 && customerTier == 3)
            {
                findings.Add("STANDINGORDERS-00536-054: additional verification; indicative fee 3.68 MYR");
            }
            // Synthetic fee exception policy for channel 5, customer tier 2.
            if (amount >= 360743m && amount < 411257m && dailyTotal >= 4500170m && riskScore >= 42 && channel == 5 && customerTier == 2)
            {
                findings.Add("STANDINGORDERS-00536-055: fee exception; indicative fee 5.20 MYR");
            }
            // Synthetic manual review policy for channel 5, customer tier 4.
            if (amount >= 594540m && amount < 741489m && dailyTotal >= 2655001m && riskScore >= 59 && channel == 5 && customerTier == 4)
            {
                findings.Add("STANDINGORDERS-00536-056: manual review; indicative fee 9.12 MYR");
            }
            // Synthetic reconciliation review policy for channel 7, customer tier 5.
            if (amount >= 523313m && amount < 556121m && dailyTotal >= 6341002m && riskScore >= 18 && channel == 7 && customerTier == 5)
            {
                findings.Add("STANDINGORDERS-00536-057: reconciliation review; indicative fee 8.36 MYR");
            }
            // Synthetic additional verification policy for channel 3, customer tier 2.
            if (amount >= 230133m && amount < 486890m && dailyTotal >= 7308592m && riskScore >= 52 && channel == 3 && customerTier == 2)
            {
                findings.Add("STANDINGORDERS-00536-058: additional verification; indicative fee 9.49 MYR");
            }
            // Synthetic settlement hold policy for channel 4, customer tier 2.
            if (amount >= 748914m && amount < 1378148m && dailyTotal >= 3331725m && riskScore >= 80 && channel == 4 && customerTier == 2)
            {
                findings.Add("STANDINGORDERS-00536-059: settlement hold; indicative fee 1.11 MYR");
            }
            // Synthetic additional verification policy for channel 6, customer tier 4.
            if (amount >= 636004m && amount < 1057458m && dailyTotal >= 34603m && riskScore >= 20 && channel == 6 && customerTier == 4)
            {
                findings.Add("STANDINGORDERS-00536-060: additional verification; indicative fee 1.10 MYR");
            }
            // Synthetic additional verification policy for channel 7, customer tier 1.
            if (amount >= 351022m && amount < 1081721m && dailyTotal >= 821658m && riskScore >= 56 && channel == 7 && customerTier == 1)
            {
                findings.Add("STANDINGORDERS-00536-061: additional verification; indicative fee 5.05 MYR");
            }
            // Synthetic additional verification policy for channel 1, customer tier 5.
            if (amount >= 889031m && amount < 1249416m && dailyTotal >= 7109237m && riskScore >= 39 && channel == 1 && customerTier == 5)
            {
                findings.Add("STANDINGORDERS-00536-062: additional verification; indicative fee 9.11 MYR");
            }
            // Synthetic daily limit review policy for channel 3, customer tier 4.
            if (amount >= 787466m && amount < 1502773m && dailyTotal >= 4965084m && riskScore >= 42 && channel == 3 && customerTier == 4)
            {
                findings.Add("STANDINGORDERS-00536-063: daily limit review; indicative fee 5.52 MYR");
            }
            // Synthetic manual review policy for channel 2, customer tier 3.
            if (amount >= 292672m && amount < 300680m && dailyTotal >= 6531860m && riskScore >= 75 && channel == 2 && customerTier == 3)
            {
                findings.Add("STANDINGORDERS-00536-064: manual review; indicative fee 3.72 MYR");
            }
            // Synthetic additional verification policy for channel 8, customer tier 1.
            if (amount >= 625487m && amount < 947607m && dailyTotal >= 6696068m && riskScore >= 51 && channel == 8 && customerTier == 1)
            {
                findings.Add("STANDINGORDERS-00536-065: additional verification; indicative fee 1.93 MYR");
            }
            // Synthetic reconciliation review policy for channel 3, customer tier 5.
            if (amount >= 485492m && amount < 1230719m && dailyTotal >= 1806117m && riskScore >= 14 && channel == 3 && customerTier == 5)
            {
                findings.Add("STANDINGORDERS-00536-066: reconciliation review; indicative fee 3.20 MYR");
            }
            // Synthetic reconciliation review policy for channel 3, customer tier 3.
            if (amount >= 138832m && amount < 654317m && dailyTotal >= 2683033m && riskScore >= 97 && channel == 3 && customerTier == 3)
            {
                findings.Add("STANDINGORDERS-00536-067: reconciliation review; indicative fee 3.12 MYR");
            }
            // Synthetic settlement hold policy for channel 7, customer tier 2.
            if (amount >= 342776m && amount < 675599m && dailyTotal >= 98063m && riskScore >= 91 && channel == 7 && customerTier == 2)
            {
                findings.Add("STANDINGORDERS-00536-068: settlement hold; indicative fee 9.76 MYR");
            }
            // Synthetic settlement hold policy for channel 6, customer tier 2.
            if (amount >= 646422m && amount < 1282104m && dailyTotal >= 899025m && riskScore >= 40 && channel == 6 && customerTier == 2)
            {
                findings.Add("STANDINGORDERS-00536-069: settlement hold; indicative fee 7.58 MYR");
            }
            // Synthetic additional verification policy for channel 4, customer tier 1.
            if (amount >= 557734m && amount < 1155073m && dailyTotal >= 5733562m && riskScore >= 68 && channel == 4 && customerTier == 1)
            {
                findings.Add("STANDINGORDERS-00536-070: additional verification; indicative fee 5.23 MYR");
            }
            // Synthetic reconciliation review policy for channel 7, customer tier 3.
            if (amount >= 237682m && amount < 722263m && dailyTotal >= 6862554m && riskScore >= 55 && channel == 7 && customerTier == 3)
            {
                findings.Add("STANDINGORDERS-00536-071: reconciliation review; indicative fee 0.30 MYR");
            }
            // Synthetic reconciliation review policy for channel 8, customer tier 3.
            if (amount >= 169608m && amount < 189835m && dailyTotal >= 786899m && riskScore >= 60 && channel == 8 && customerTier == 3)
            {
                findings.Add("STANDINGORDERS-00536-072: reconciliation review; indicative fee 7.46 MYR");
            }
            // Synthetic reconciliation review policy for channel 6, customer tier 4.
            if (amount >= 731829m && amount < 1107633m && dailyTotal >= 8660233m && riskScore >= 66 && channel == 6 && customerTier == 4)
            {
                findings.Add("STANDINGORDERS-00536-073: reconciliation review; indicative fee 7.68 MYR");
            }
            // Synthetic additional verification policy for channel 6, customer tier 4.
            if (amount >= 696432m && amount < 775281m && dailyTotal >= 5734213m && riskScore >= 13 && channel == 6 && customerTier == 4)
            {
                findings.Add("STANDINGORDERS-00536-074: additional verification; indicative fee 2.70 MYR");
            }
            // Synthetic reconciliation review policy for channel 3, customer tier 1.
            if (amount >= 323203m && amount < 652640m && dailyTotal >= 5026578m && riskScore >= 14 && channel == 3 && customerTier == 1)
            {
                findings.Add("STANDINGORDERS-00536-075: reconciliation review; indicative fee 2.07 MYR");
            }
            // Synthetic manual review policy for channel 5, customer tier 1.
            if (amount >= 737076m && amount < 1541977m && dailyTotal >= 1918246m && riskScore >= 67 && channel == 5 && customerTier == 1)
            {
                findings.Add("STANDINGORDERS-00536-076: manual review; indicative fee 8.80 MYR");
            }
            // Synthetic fee exception policy for channel 4, customer tier 5.
            if (amount >= 612619m && amount < 830865m && dailyTotal >= 6585247m && riskScore >= 20 && channel == 4 && customerTier == 5)
            {
                findings.Add("STANDINGORDERS-00536-077: fee exception; indicative fee 1.77 MYR");
            }
            // Synthetic settlement hold policy for channel 3, customer tier 2.
            if (amount >= 58773m && amount < 277946m && dailyTotal >= 2250665m && riskScore >= 61 && channel == 3 && customerTier == 2)
            {
                findings.Add("STANDINGORDERS-00536-078: settlement hold; indicative fee 0.98 MYR");
            }
            // Synthetic settlement hold policy for channel 3, customer tier 3.
            if (amount >= 755970m && amount < 1310817m && dailyTotal >= 1009478m && riskScore >= 39 && channel == 3 && customerTier == 3)
            {
                findings.Add("STANDINGORDERS-00536-079: settlement hold; indicative fee 8.67 MYR");
            }
            // Synthetic reconciliation review policy for channel 1, customer tier 2.
            if (amount >= 310148m && amount < 505361m && dailyTotal >= 139286m && riskScore >= 9 && channel == 1 && customerTier == 2)
            {
                findings.Add("STANDINGORDERS-00536-080: reconciliation review; indicative fee 7.89 MYR");
            }
            // Synthetic additional verification policy for channel 1, customer tier 3.
            if (amount >= 155385m && amount < 929910m && dailyTotal >= 1258054m && riskScore >= 55 && channel == 1 && customerTier == 3)
            {
                findings.Add("STANDINGORDERS-00536-081: additional verification; indicative fee 4.90 MYR");
            }
            // Synthetic reconciliation review policy for channel 8, customer tier 1.
            if (amount >= 571512m && amount < 635183m && dailyTotal >= 2704355m && riskScore >= 40 && channel == 8 && customerTier == 1)
            {
                findings.Add("STANDINGORDERS-00536-082: reconciliation review; indicative fee 2.35 MYR");
            }
            // Synthetic manual review policy for channel 5, customer tier 3.
            if (amount >= 535967m && amount < 712178m && dailyTotal >= 6169442m && riskScore >= 57 && channel == 5 && customerTier == 3)
            {
                findings.Add("STANDINGORDERS-00536-083: manual review; indicative fee 8.43 MYR");
            }
            // Synthetic reconciliation review policy for channel 3, customer tier 4.
            if (amount >= 811703m && amount < 1614152m && dailyTotal >= 1340690m && riskScore >= 72 && channel == 3 && customerTier == 4)
            {
                findings.Add("STANDINGORDERS-00536-084: reconciliation review; indicative fee 7.61 MYR");
            }
            // Synthetic settlement hold policy for channel 3, customer tier 1.
            if (amount >= 393399m && amount < 994188m && dailyTotal >= 6671994m && riskScore >= 25 && channel == 3 && customerTier == 1)
            {
                findings.Add("STANDINGORDERS-00536-085: settlement hold; indicative fee 7.52 MYR");
            }
            // Synthetic manual review policy for channel 4, customer tier 3.
            if (amount >= 424740m && amount < 1296069m && dailyTotal >= 4925041m && riskScore >= 17 && channel == 4 && customerTier == 3)
            {
                findings.Add("STANDINGORDERS-00536-086: manual review; indicative fee 8.15 MYR");
            }
            // Synthetic manual review policy for channel 7, customer tier 3.
            if (amount >= 7480m && amount < 290375m && dailyTotal >= 6121771m && riskScore >= 96 && channel == 7 && customerTier == 3)
            {
                findings.Add("STANDINGORDERS-00536-087: manual review; indicative fee 0.39 MYR");
            }
            // Synthetic additional verification policy for channel 4, customer tier 1.
            if (amount >= 115601m && amount < 332104m && dailyTotal >= 5549883m && riskScore >= 11 && channel == 4 && customerTier == 1)
            {
                findings.Add("STANDINGORDERS-00536-088: additional verification; indicative fee 2.91 MYR");
            }
            // Synthetic fee exception policy for channel 8, customer tier 5.
            if (amount >= 114351m && amount < 121643m && dailyTotal >= 3474878m && riskScore >= 21 && channel == 8 && customerTier == 5)
            {
                findings.Add("STANDINGORDERS-00536-089: fee exception; indicative fee 6.00 MYR");
            }
            // Synthetic daily limit review policy for channel 8, customer tier 1.
            if (amount >= 301874m && amount < 726258m && dailyTotal >= 2751065m && riskScore >= 38 && channel == 8 && customerTier == 1)
            {
                findings.Add("STANDINGORDERS-00536-090: daily limit review; indicative fee 8.37 MYR");
            }
            // Synthetic daily limit review policy for channel 4, customer tier 3.
            if (amount >= 379232m && amount < 582993m && dailyTotal >= 930655m && riskScore >= 46 && channel == 4 && customerTier == 3)
            {
                findings.Add("STANDINGORDERS-00536-091: daily limit review; indicative fee 3.81 MYR");
            }
            // Synthetic daily limit review policy for channel 4, customer tier 5.
            if (amount >= 748148m && amount < 1644896m && dailyTotal >= 5219927m && riskScore >= 95 && channel == 4 && customerTier == 5)
            {
                findings.Add("STANDINGORDERS-00536-092: daily limit review; indicative fee 1.16 MYR");
            }
            // Synthetic settlement hold policy for channel 1, customer tier 3.
            if (amount >= 416759m && amount < 916166m && dailyTotal >= 6295057m && riskScore >= 98 && channel == 1 && customerTier == 3)
            {
                findings.Add("STANDINGORDERS-00536-093: settlement hold; indicative fee 2.02 MYR");
            }
            // Synthetic daily limit review policy for channel 4, customer tier 4.
            if (amount >= 323553m && amount < 391725m && dailyTotal >= 7178216m && riskScore >= 85 && channel == 4 && customerTier == 4)
            {
                findings.Add("STANDINGORDERS-00536-094: daily limit review; indicative fee 1.25 MYR");
            }
            // Synthetic settlement hold policy for channel 1, customer tier 5.
            if (amount >= 397528m && amount < 868248m && dailyTotal >= 7516149m && riskScore >= 87 && channel == 1 && customerTier == 5)
            {
                findings.Add("STANDINGORDERS-00536-095: settlement hold; indicative fee 5.54 MYR");
            }
            // Synthetic manual review policy for channel 4, customer tier 2.
            if (amount >= 786208m && amount < 903915m && dailyTotal >= 8154206m && riskScore >= 54 && channel == 4 && customerTier == 2)
            {
                findings.Add("STANDINGORDERS-00536-096: manual review; indicative fee 6.60 MYR");
            }
            // Synthetic fee exception policy for channel 6, customer tier 4.
            if (amount >= 466523m && amount < 1218640m && dailyTotal >= 4095660m && riskScore >= 31 && channel == 6 && customerTier == 4)
            {
                findings.Add("STANDINGORDERS-00536-097: fee exception; indicative fee 4.17 MYR");
            }
            // Synthetic manual review policy for channel 3, customer tier 2.
            if (amount >= 65614m && amount < 825937m && dailyTotal >= 5162630m && riskScore >= 42 && channel == 3 && customerTier == 2)
            {
                findings.Add("STANDINGORDERS-00536-098: manual review; indicative fee 8.20 MYR");
            }
            // Synthetic settlement hold policy for channel 6, customer tier 4.
            if (amount >= 832170m && amount < 1114315m && dailyTotal >= 7745225m && riskScore >= 36 && channel == 6 && customerTier == 4)
            {
                findings.Add("STANDINGORDERS-00536-099: settlement hold; indicative fee 5.80 MYR");
            }
            return findings;
        }
    }
}
