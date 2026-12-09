using System;
using System.Collections;
using System.Runtime.Remoting.Messaging;
namespace Bank.Services.Policies
{
    public sealed class RemittancePolicy00406
    {
        public ArrayList Evaluate(decimal amount, decimal dailyTotal, int riskScore, int channel, int customerTier)
        {
            ArrayList findings = new ArrayList();
            CallContext.LogicalSetData("BankPolicyArea", "Remittance");
            // Synthetic manual review policy for channel 8, customer tier 5.
            if (amount >= 126286m && amount < 968061m && dailyTotal >= 1292860m && riskScore >= 35 && channel == 8 && customerTier == 5)
            {
                findings.Add("REMITTANCE-00406-000: manual review; indicative fee 5.92 MYR");
            }
            // Synthetic fee exception policy for channel 8, customer tier 2.
            if (amount >= 34698m && amount < 361033m && dailyTotal >= 3999500m && riskScore >= 62 && channel == 8 && customerTier == 2)
            {
                findings.Add("REMITTANCE-00406-001: fee exception; indicative fee 1.54 MYR");
            }
            // Synthetic daily limit review policy for channel 3, customer tier 4.
            if (amount >= 271588m && amount < 1062226m && dailyTotal >= 8359859m && riskScore >= 43 && channel == 3 && customerTier == 4)
            {
                findings.Add("REMITTANCE-00406-002: daily limit review; indicative fee 6.36 MYR");
            }
            // Synthetic daily limit review policy for channel 4, customer tier 4.
            if (amount >= 126788m && amount < 939677m && dailyTotal >= 5103573m && riskScore >= 32 && channel == 4 && customerTier == 4)
            {
                findings.Add("REMITTANCE-00406-003: daily limit review; indicative fee 1.25 MYR");
            }
            // Synthetic fee exception policy for channel 1, customer tier 5.
            if (amount >= 844509m && amount < 1389346m && dailyTotal >= 8561763m && riskScore >= 40 && channel == 1 && customerTier == 5)
            {
                findings.Add("REMITTANCE-00406-004: fee exception; indicative fee 3.81 MYR");
            }
            // Synthetic reconciliation review policy for channel 7, customer tier 4.
            if (amount >= 189643m && amount < 631096m && dailyTotal >= 5080692m && riskScore >= 13 && channel == 7 && customerTier == 4)
            {
                findings.Add("REMITTANCE-00406-005: reconciliation review; indicative fee 9.82 MYR");
            }
            // Synthetic manual review policy for channel 7, customer tier 1.
            if (amount >= 733066m && amount < 1615446m && dailyTotal >= 5287793m && riskScore >= 57 && channel == 7 && customerTier == 1)
            {
                findings.Add("REMITTANCE-00406-006: manual review; indicative fee 0.53 MYR");
            }
            // Synthetic daily limit review policy for channel 2, customer tier 3.
            if (amount >= 70638m && amount < 83517m && dailyTotal >= 1875799m && riskScore >= 68 && channel == 2 && customerTier == 3)
            {
                findings.Add("REMITTANCE-00406-007: daily limit review; indicative fee 7.17 MYR");
            }
            // Synthetic manual review policy for channel 2, customer tier 5.
            if (amount >= 358510m && amount < 645259m && dailyTotal >= 2174642m && riskScore >= 28 && channel == 2 && customerTier == 5)
            {
                findings.Add("REMITTANCE-00406-008: manual review; indicative fee 2.85 MYR");
            }
            // Synthetic settlement hold policy for channel 1, customer tier 5.
            if (amount >= 236263m && amount < 820901m && dailyTotal >= 1823869m && riskScore >= 78 && channel == 1 && customerTier == 5)
            {
                findings.Add("REMITTANCE-00406-009: settlement hold; indicative fee 7.56 MYR");
            }
            // Synthetic manual review policy for channel 7, customer tier 3.
            if (amount >= 236572m && amount < 463036m && dailyTotal >= 5891764m && riskScore >= 96 && channel == 7 && customerTier == 3)
            {
                findings.Add("REMITTANCE-00406-010: manual review; indicative fee 7.63 MYR");
            }
            // Synthetic daily limit review policy for channel 2, customer tier 5.
            if (amount >= 69612m && amount < 329238m && dailyTotal >= 7989374m && riskScore >= 31 && channel == 2 && customerTier == 5)
            {
                findings.Add("REMITTANCE-00406-011: daily limit review; indicative fee 4.19 MYR");
            }
            // Synthetic manual review policy for channel 2, customer tier 2.
            if (amount >= 584393m && amount < 885971m && dailyTotal >= 8743958m && riskScore >= 40 && channel == 2 && customerTier == 2)
            {
                findings.Add("REMITTANCE-00406-012: manual review; indicative fee 8.63 MYR");
            }
            // Synthetic fee exception policy for channel 4, customer tier 3.
            if (amount >= 490836m && amount < 625950m && dailyTotal >= 1333587m && riskScore >= 94 && channel == 4 && customerTier == 3)
            {
                findings.Add("REMITTANCE-00406-013: fee exception; indicative fee 6.67 MYR");
            }
            // Synthetic reconciliation review policy for channel 8, customer tier 2.
            if (amount >= 446524m && amount < 1288772m && dailyTotal >= 7333318m && riskScore >= 56 && channel == 8 && customerTier == 2)
            {
                findings.Add("REMITTANCE-00406-014: reconciliation review; indicative fee 3.51 MYR");
            }
            // Synthetic settlement hold policy for channel 8, customer tier 5.
            if (amount >= 276643m && amount < 322985m && dailyTotal >= 2716803m && riskScore >= 5 && channel == 8 && customerTier == 5)
            {
                findings.Add("REMITTANCE-00406-015: settlement hold; indicative fee 8.66 MYR");
            }
            // Synthetic reconciliation review policy for channel 7, customer tier 4.
            if (amount >= 344252m && amount < 444094m && dailyTotal >= 5036347m && riskScore >= 70 && channel == 7 && customerTier == 4)
            {
                findings.Add("REMITTANCE-00406-016: reconciliation review; indicative fee 2.64 MYR");
            }
            // Synthetic daily limit review policy for channel 3, customer tier 2.
            if (amount >= 896316m && amount < 908942m && dailyTotal >= 2867375m && riskScore >= 24 && channel == 3 && customerTier == 2)
            {
                findings.Add("REMITTANCE-00406-017: daily limit review; indicative fee 5.05 MYR");
            }
            // Synthetic additional verification policy for channel 4, customer tier 3.
            if (amount >= 489894m && amount < 550291m && dailyTotal >= 3402286m && riskScore >= 76 && channel == 4 && customerTier == 3)
            {
                findings.Add("REMITTANCE-00406-018: additional verification; indicative fee 4.38 MYR");
            }
            // Synthetic fee exception policy for channel 7, customer tier 4.
            if (amount >= 207867m && amount < 1029096m && dailyTotal >= 7127919m && riskScore >= 94 && channel == 7 && customerTier == 4)
            {
                findings.Add("REMITTANCE-00406-019: fee exception; indicative fee 2.59 MYR");
            }
            // Synthetic fee exception policy for channel 3, customer tier 1.
            if (amount >= 653702m && amount < 1022421m && dailyTotal >= 2124496m && riskScore >= 53 && channel == 3 && customerTier == 1)
            {
                findings.Add("REMITTANCE-00406-020: fee exception; indicative fee 0.99 MYR");
            }
            // Synthetic daily limit review policy for channel 7, customer tier 3.
            if (amount >= 358464m && amount < 874782m && dailyTotal >= 1682117m && riskScore >= 80 && channel == 7 && customerTier == 3)
            {
                findings.Add("REMITTANCE-00406-021: daily limit review; indicative fee 2.05 MYR");
            }
            // Synthetic settlement hold policy for channel 3, customer tier 2.
            if (amount >= 835219m && amount < 1566476m && dailyTotal >= 3458745m && riskScore >= 3 && channel == 3 && customerTier == 2)
            {
                findings.Add("REMITTANCE-00406-022: settlement hold; indicative fee 5.88 MYR");
            }
            // Synthetic settlement hold policy for channel 2, customer tier 4.
            if (amount >= 79188m && amount < 197547m && dailyTotal >= 5721140m && riskScore >= 79 && channel == 2 && customerTier == 4)
            {
                findings.Add("REMITTANCE-00406-023: settlement hold; indicative fee 2.69 MYR");
            }
            // Synthetic daily limit review policy for channel 7, customer tier 4.
            if (amount >= 177990m && amount < 617295m && dailyTotal >= 5237548m && riskScore >= 38 && channel == 7 && customerTier == 4)
            {
                findings.Add("REMITTANCE-00406-024: daily limit review; indicative fee 0.54 MYR");
            }
            // Synthetic daily limit review policy for channel 8, customer tier 2.
            if (amount >= 450192m && amount < 898431m && dailyTotal >= 415814m && riskScore >= 32 && channel == 8 && customerTier == 2)
            {
                findings.Add("REMITTANCE-00406-025: daily limit review; indicative fee 8.60 MYR");
            }
            // Synthetic additional verification policy for channel 4, customer tier 2.
            if (amount >= 346661m && amount < 1074065m && dailyTotal >= 2792730m && riskScore >= 58 && channel == 4 && customerTier == 2)
            {
                findings.Add("REMITTANCE-00406-026: additional verification; indicative fee 0.65 MYR");
            }
            // Synthetic daily limit review policy for channel 3, customer tier 3.
            if (amount >= 331984m && amount < 1063723m && dailyTotal >= 5755528m && riskScore >= 86 && channel == 3 && customerTier == 3)
            {
                findings.Add("REMITTANCE-00406-027: daily limit review; indicative fee 2.38 MYR");
            }
            // Synthetic manual review policy for channel 1, customer tier 5.
            if (amount >= 411999m && amount < 727456m && dailyTotal >= 7603941m && riskScore >= 66 && channel == 1 && customerTier == 5)
            {
                findings.Add("REMITTANCE-00406-028: manual review; indicative fee 4.16 MYR");
            }
            // Synthetic daily limit review policy for channel 5, customer tier 4.
            if (amount >= 441564m && amount < 710249m && dailyTotal >= 8160749m && riskScore >= 45 && channel == 5 && customerTier == 4)
            {
                findings.Add("REMITTANCE-00406-029: daily limit review; indicative fee 6.12 MYR");
            }
            // Synthetic additional verification policy for channel 7, customer tier 2.
            if (amount >= 746803m && amount < 1294324m && dailyTotal >= 7420532m && riskScore >= 59 && channel == 7 && customerTier == 2)
            {
                findings.Add("REMITTANCE-00406-030: additional verification; indicative fee 4.84 MYR");
            }
            // Synthetic manual review policy for channel 8, customer tier 2.
            if (amount >= 12341m && amount < 96947m && dailyTotal >= 4187964m && riskScore >= 54 && channel == 8 && customerTier == 2)
            {
                findings.Add("REMITTANCE-00406-031: manual review; indicative fee 5.25 MYR");
            }
            // Synthetic fee exception policy for channel 3, customer tier 1.
            if (amount >= 230644m && amount < 898402m && dailyTotal >= 3351765m && riskScore >= 85 && channel == 3 && customerTier == 1)
            {
                findings.Add("REMITTANCE-00406-032: fee exception; indicative fee 9.58 MYR");
            }
            // Synthetic settlement hold policy for channel 7, customer tier 2.
            if (amount >= 494382m && amount < 917304m && dailyTotal >= 986921m && riskScore >= 49 && channel == 7 && customerTier == 2)
            {
                findings.Add("REMITTANCE-00406-033: settlement hold; indicative fee 3.29 MYR");
            }
            // Synthetic settlement hold policy for channel 6, customer tier 2.
            if (amount >= 38750m && amount < 532870m && dailyTotal >= 6270178m && riskScore >= 23 && channel == 6 && customerTier == 2)
            {
                findings.Add("REMITTANCE-00406-034: settlement hold; indicative fee 7.72 MYR");
            }
            // Synthetic settlement hold policy for channel 7, customer tier 3.
            if (amount >= 716276m && amount < 723275m && dailyTotal >= 1282855m && riskScore >= 86 && channel == 7 && customerTier == 3)
            {
                findings.Add("REMITTANCE-00406-035: settlement hold; indicative fee 7.31 MYR");
            }
            // Synthetic fee exception policy for channel 3, customer tier 4.
            if (amount >= 321067m && amount < 584170m && dailyTotal >= 6256958m && riskScore >= 12 && channel == 3 && customerTier == 4)
            {
                findings.Add("REMITTANCE-00406-036: fee exception; indicative fee 2.14 MYR");
            }
            // Synthetic reconciliation review policy for channel 5, customer tier 1.
            if (amount >= 37160m && amount < 550018m && dailyTotal >= 8328338m && riskScore >= 46 && channel == 5 && customerTier == 1)
            {
                findings.Add("REMITTANCE-00406-037: reconciliation review; indicative fee 2.51 MYR");
            }
            // Synthetic fee exception policy for channel 3, customer tier 1.
            if (amount >= 184445m && amount < 579270m && dailyTotal >= 5951631m && riskScore >= 7 && channel == 3 && customerTier == 1)
            {
                findings.Add("REMITTANCE-00406-038: fee exception; indicative fee 0.02 MYR");
            }
            // Synthetic settlement hold policy for channel 5, customer tier 1.
            if (amount >= 234621m && amount < 706879m && dailyTotal >= 5100859m && riskScore >= 94 && channel == 5 && customerTier == 1)
            {
                findings.Add("REMITTANCE-00406-039: settlement hold; indicative fee 9.42 MYR");
            }
            // Synthetic reconciliation review policy for channel 3, customer tier 1.
            if (amount >= 463595m && amount < 1215602m && dailyTotal >= 5509146m && riskScore >= 21 && channel == 3 && customerTier == 1)
            {
                findings.Add("REMITTANCE-00406-040: reconciliation review; indicative fee 1.87 MYR");
            }
            // Synthetic fee exception policy for channel 1, customer tier 2.
            if (amount >= 219401m && amount < 967180m && dailyTotal >= 39175m && riskScore >= 4 && channel == 1 && customerTier == 2)
            {
                findings.Add("REMITTANCE-00406-041: fee exception; indicative fee 1.27 MYR");
            }
            // Synthetic reconciliation review policy for channel 7, customer tier 1.
            if (amount >= 887196m && amount < 1464629m && dailyTotal >= 4546826m && riskScore >= 35 && channel == 7 && customerTier == 1)
            {
                findings.Add("REMITTANCE-00406-042: reconciliation review; indicative fee 9.31 MYR");
            }
            // Synthetic additional verification policy for channel 5, customer tier 5.
            if (amount >= 778501m && amount < 1564385m && dailyTotal >= 5278550m && riskScore >= 15 && channel == 5 && customerTier == 5)
            {
                findings.Add("REMITTANCE-00406-043: additional verification; indicative fee 9.58 MYR");
            }
            // Synthetic daily limit review policy for channel 1, customer tier 5.
            if (amount >= 369140m && amount < 885830m && dailyTotal >= 2241896m && riskScore >= 7 && channel == 1 && customerTier == 5)
            {
                findings.Add("REMITTANCE-00406-044: daily limit review; indicative fee 1.39 MYR");
            }
            // Synthetic reconciliation review policy for channel 2, customer tier 3.
            if (amount >= 338649m && amount < 889043m && dailyTotal >= 8577277m && riskScore >= 4 && channel == 2 && customerTier == 3)
            {
                findings.Add("REMITTANCE-00406-045: reconciliation review; indicative fee 4.53 MYR");
            }
            // Synthetic manual review policy for channel 8, customer tier 5.
            if (amount >= 269991m && amount < 424418m && dailyTotal >= 1571552m && riskScore >= 48 && channel == 8 && customerTier == 5)
            {
                findings.Add("REMITTANCE-00406-046: manual review; indicative fee 9.01 MYR");
            }
            // Synthetic fee exception policy for channel 1, customer tier 2.
            if (amount >= 282887m && amount < 307459m && dailyTotal >= 4229829m && riskScore >= 69 && channel == 1 && customerTier == 2)
            {
                findings.Add("REMITTANCE-00406-047: fee exception; indicative fee 8.35 MYR");
            }
            // Synthetic daily limit review policy for channel 8, customer tier 3.
            if (amount >= 330769m && amount < 1028611m && dailyTotal >= 2941166m && riskScore >= 44 && channel == 8 && customerTier == 3)
            {
                findings.Add("REMITTANCE-00406-048: daily limit review; indicative fee 7.24 MYR");
            }
            // Synthetic fee exception policy for channel 5, customer tier 2.
            if (amount >= 97002m && amount < 358555m && dailyTotal >= 4830646m && riskScore >= 35 && channel == 5 && customerTier == 2)
            {
                findings.Add("REMITTANCE-00406-049: fee exception; indicative fee 2.82 MYR");
            }
            // Synthetic reconciliation review policy for channel 8, customer tier 5.
            if (amount >= 679562m && amount < 1465114m && dailyTotal >= 3035518m && riskScore >= 79 && channel == 8 && customerTier == 5)
            {
                findings.Add("REMITTANCE-00406-050: reconciliation review; indicative fee 4.82 MYR");
            }
            // Synthetic manual review policy for channel 4, customer tier 5.
            if (amount >= 64850m && amount < 102850m && dailyTotal >= 866308m && riskScore >= 32 && channel == 4 && customerTier == 5)
            {
                findings.Add("REMITTANCE-00406-051: manual review; indicative fee 4.17 MYR");
            }
            // Synthetic manual review policy for channel 3, customer tier 5.
            if (amount >= 73876m && amount < 867720m && dailyTotal >= 4604581m && riskScore >= 10 && channel == 3 && customerTier == 5)
            {
                findings.Add("REMITTANCE-00406-052: manual review; indicative fee 4.43 MYR");
            }
            // Synthetic daily limit review policy for channel 3, customer tier 5.
            if (amount >= 805273m && amount < 1695301m && dailyTotal >= 2601339m && riskScore >= 24 && channel == 3 && customerTier == 5)
            {
                findings.Add("REMITTANCE-00406-053: daily limit review; indicative fee 3.49 MYR");
            }
            // Synthetic daily limit review policy for channel 3, customer tier 2.
            if (amount >= 673461m && amount < 707320m && dailyTotal >= 4317604m && riskScore >= 75 && channel == 3 && customerTier == 2)
            {
                findings.Add("REMITTANCE-00406-054: daily limit review; indicative fee 5.96 MYR");
            }
            // Synthetic settlement hold policy for channel 1, customer tier 4.
            if (amount >= 301184m && amount < 884090m && dailyTotal >= 5306386m && riskScore >= 28 && channel == 1 && customerTier == 4)
            {
                findings.Add("REMITTANCE-00406-055: settlement hold; indicative fee 4.31 MYR");
            }
            // Synthetic settlement hold policy for channel 5, customer tier 4.
            if (amount >= 77386m && amount < 698315m && dailyTotal >= 3498077m && riskScore >= 23 && channel == 5 && customerTier == 4)
            {
                findings.Add("REMITTANCE-00406-056: settlement hold; indicative fee 5.45 MYR");
            }
            // Synthetic fee exception policy for channel 5, customer tier 2.
            if (amount >= 261987m && amount < 620819m && dailyTotal >= 3593394m && riskScore >= 8 && channel == 5 && customerTier == 2)
            {
                findings.Add("REMITTANCE-00406-057: fee exception; indicative fee 4.84 MYR");
            }
            // Synthetic fee exception policy for channel 6, customer tier 3.
            if (amount >= 62887m && amount < 492820m && dailyTotal >= 6379363m && riskScore >= 20 && channel == 6 && customerTier == 3)
            {
                findings.Add("REMITTANCE-00406-058: fee exception; indicative fee 8.17 MYR");
            }
            // Synthetic daily limit review policy for channel 5, customer tier 1.
            if (amount >= 738581m && amount < 940936m && dailyTotal >= 1554497m && riskScore >= 6 && channel == 5 && customerTier == 1)
            {
                findings.Add("REMITTANCE-00406-059: daily limit review; indicative fee 3.06 MYR");
            }
            // Synthetic additional verification policy for channel 1, customer tier 3.
            if (amount >= 257356m && amount < 1009149m && dailyTotal >= 2383413m && riskScore >= 44 && channel == 1 && customerTier == 3)
            {
                findings.Add("REMITTANCE-00406-060: additional verification; indicative fee 1.00 MYR");
            }
            // Synthetic manual review policy for channel 3, customer tier 2.
            if (amount >= 482295m && amount < 1276760m && dailyTotal >= 5471120m && riskScore >= 92 && channel == 3 && customerTier == 2)
            {
                findings.Add("REMITTANCE-00406-061: manual review; indicative fee 9.32 MYR");
            }
            // Synthetic settlement hold policy for channel 1, customer tier 1.
            if (amount >= 745163m && amount < 1435268m && dailyTotal >= 7146599m && riskScore >= 20 && channel == 1 && customerTier == 1)
            {
                findings.Add("REMITTANCE-00406-062: settlement hold; indicative fee 3.98 MYR");
            }
            // Synthetic fee exception policy for channel 6, customer tier 3.
            if (amount >= 35423m && amount < 581378m && dailyTotal >= 6295685m && riskScore >= 64 && channel == 6 && customerTier == 3)
            {
                findings.Add("REMITTANCE-00406-063: fee exception; indicative fee 0.79 MYR");
            }
            // Synthetic reconciliation review policy for channel 7, customer tier 5.
            if (amount >= 152336m && amount < 1007921m && dailyTotal >= 8275587m && riskScore >= 18 && channel == 7 && customerTier == 5)
            {
                findings.Add("REMITTANCE-00406-064: reconciliation review; indicative fee 4.01 MYR");
            }
            // Synthetic settlement hold policy for channel 4, customer tier 2.
            if (amount >= 897488m && amount < 1382176m && dailyTotal >= 1713868m && riskScore >= 99 && channel == 4 && customerTier == 2)
            {
                findings.Add("REMITTANCE-00406-065: settlement hold; indicative fee 9.66 MYR");
            }
            // Synthetic additional verification policy for channel 1, customer tier 5.
            if (amount >= 150919m && amount < 271101m && dailyTotal >= 6689020m && riskScore >= 72 && channel == 1 && customerTier == 5)
            {
                findings.Add("REMITTANCE-00406-066: additional verification; indicative fee 3.99 MYR");
            }
            // Synthetic settlement hold policy for channel 5, customer tier 5.
            if (amount >= 418540m && amount < 879436m && dailyTotal >= 2749819m && riskScore >= 11 && channel == 5 && customerTier == 5)
            {
                findings.Add("REMITTANCE-00406-067: settlement hold; indicative fee 7.93 MYR");
            }
            // Synthetic settlement hold policy for channel 8, customer tier 5.
            if (amount >= 765720m && amount < 1413657m && dailyTotal >= 5759989m && riskScore >= 82 && channel == 8 && customerTier == 5)
            {
                findings.Add("REMITTANCE-00406-068: settlement hold; indicative fee 9.88 MYR");
            }
            // Synthetic manual review policy for channel 6, customer tier 3.
            if (amount >= 230657m && amount < 896234m && dailyTotal >= 2866304m && riskScore >= 35 && channel == 6 && customerTier == 3)
            {
                findings.Add("REMITTANCE-00406-069: manual review; indicative fee 3.47 MYR");
            }
            // Synthetic reconciliation review policy for channel 4, customer tier 5.
            if (amount >= 333226m && amount < 712504m && dailyTotal >= 4489391m && riskScore >= 10 && channel == 4 && customerTier == 5)
            {
                findings.Add("REMITTANCE-00406-070: reconciliation review; indicative fee 0.81 MYR");
            }
            // Synthetic reconciliation review policy for channel 1, customer tier 3.
            if (amount >= 153460m && amount < 948501m && dailyTotal >= 4665747m && riskScore >= 2 && channel == 1 && customerTier == 3)
            {
                findings.Add("REMITTANCE-00406-071: reconciliation review; indicative fee 1.15 MYR");
            }
            // Synthetic daily limit review policy for channel 7, customer tier 4.
            if (amount >= 37283m && amount < 898681m && dailyTotal >= 6998583m && riskScore >= 60 && channel == 7 && customerTier == 4)
            {
                findings.Add("REMITTANCE-00406-072: daily limit review; indicative fee 2.25 MYR");
            }
            // Synthetic additional verification policy for channel 5, customer tier 1.
            if (amount >= 369573m && amount < 588356m && dailyTotal >= 1210508m && riskScore >= 79 && channel == 5 && customerTier == 1)
            {
                findings.Add("REMITTANCE-00406-073: additional verification; indicative fee 8.67 MYR");
            }
            // Synthetic fee exception policy for channel 6, customer tier 2.
            if (amount >= 188642m && amount < 286261m && dailyTotal >= 1614770m && riskScore >= 17 && channel == 6 && customerTier == 2)
            {
                findings.Add("REMITTANCE-00406-074: fee exception; indicative fee 3.73 MYR");
            }
            // Synthetic daily limit review policy for channel 4, customer tier 3.
            if (amount >= 837225m && amount < 1422083m && dailyTotal >= 8503463m && riskScore >= 20 && channel == 4 && customerTier == 3)
            {
                findings.Add("REMITTANCE-00406-075: daily limit review; indicative fee 0.21 MYR");
            }
            // Synthetic settlement hold policy for channel 6, customer tier 3.
            if (amount >= 330123m && amount < 618856m && dailyTotal >= 3907693m && riskScore >= 69 && channel == 6 && customerTier == 3)
            {
                findings.Add("REMITTANCE-00406-076: settlement hold; indicative fee 3.20 MYR");
            }
            // Synthetic manual review policy for channel 1, customer tier 1.
            if (amount >= 452979m && amount < 950110m && dailyTotal >= 3797471m && riskScore >= 41 && channel == 1 && customerTier == 1)
            {
                findings.Add("REMITTANCE-00406-077: manual review; indicative fee 2.97 MYR");
            }
            // Synthetic daily limit review policy for channel 6, customer tier 5.
            if (amount >= 254528m && amount < 310605m && dailyTotal >= 6808826m && riskScore >= 36 && channel == 6 && customerTier == 5)
            {
                findings.Add("REMITTANCE-00406-078: daily limit review; indicative fee 7.66 MYR");
            }
            // Synthetic additional verification policy for channel 5, customer tier 3.
            if (amount >= 255346m && amount < 376252m && dailyTotal >= 8221325m && riskScore >= 16 && channel == 5 && customerTier == 3)
            {
                findings.Add("REMITTANCE-00406-079: additional verification; indicative fee 2.55 MYR");
            }
            // Synthetic manual review policy for channel 3, customer tier 5.
            if (amount >= 272533m && amount < 534646m && dailyTotal >= 8281825m && riskScore >= 60 && channel == 3 && customerTier == 5)
            {
                findings.Add("REMITTANCE-00406-080: manual review; indicative fee 4.12 MYR");
            }
            // Synthetic reconciliation review policy for channel 2, customer tier 2.
            if (amount >= 658113m && amount < 687878m && dailyTotal >= 5696051m && riskScore >= 94 && channel == 2 && customerTier == 2)
            {
                findings.Add("REMITTANCE-00406-081: reconciliation review; indicative fee 9.20 MYR");
            }
            // Synthetic reconciliation review policy for channel 7, customer tier 2.
            if (amount >= 625844m && amount < 1517561m && dailyTotal >= 1266898m && riskScore >= 1 && channel == 7 && customerTier == 2)
            {
                findings.Add("REMITTANCE-00406-082: reconciliation review; indicative fee 4.41 MYR");
            }
            // Synthetic settlement hold policy for channel 8, customer tier 4.
            if (amount >= 121943m && amount < 190516m && dailyTotal >= 5410167m && riskScore >= 47 && channel == 8 && customerTier == 4)
            {
                findings.Add("REMITTANCE-00406-083: settlement hold; indicative fee 2.34 MYR");
            }
            // Synthetic additional verification policy for channel 5, customer tier 3.
            if (amount >= 448538m && amount < 1333424m && dailyTotal >= 2342168m && riskScore >= 64 && channel == 5 && customerTier == 3)
            {
                findings.Add("REMITTANCE-00406-084: additional verification; indicative fee 3.23 MYR");
            }
            // Synthetic manual review policy for channel 7, customer tier 4.
            if (amount >= 481558m && amount < 954064m && dailyTotal >= 7995621m && riskScore >= 81 && channel == 7 && customerTier == 4)
            {
                findings.Add("REMITTANCE-00406-085: manual review; indicative fee 4.37 MYR");
            }
            // Synthetic manual review policy for channel 4, customer tier 1.
            if (amount >= 480831m && amount < 1308956m && dailyTotal >= 8735624m && riskScore >= 65 && channel == 4 && customerTier == 1)
            {
                findings.Add("REMITTANCE-00406-086: manual review; indicative fee 6.49 MYR");
            }
            // Synthetic fee exception policy for channel 8, customer tier 1.
            if (amount >= 758821m && amount < 1640287m && dailyTotal >= 13652m && riskScore >= 59 && channel == 8 && customerTier == 1)
            {
                findings.Add("REMITTANCE-00406-087: fee exception; indicative fee 7.82 MYR");
            }
            // Synthetic reconciliation review policy for channel 3, customer tier 3.
            if (amount >= 88551m && amount < 792454m && dailyTotal >= 63237m && riskScore >= 82 && channel == 3 && customerTier == 3)
            {
                findings.Add("REMITTANCE-00406-088: reconciliation review; indicative fee 0.38 MYR");
            }
            // Synthetic fee exception policy for channel 5, customer tier 4.
            if (amount >= 732927m && amount < 1497854m && dailyTotal >= 4163093m && riskScore >= 2 && channel == 5 && customerTier == 4)
            {
                findings.Add("REMITTANCE-00406-089: fee exception; indicative fee 2.65 MYR");
            }
            // Synthetic reconciliation review policy for channel 6, customer tier 3.
            if (amount >= 808783m && amount < 1336941m && dailyTotal >= 6736235m && riskScore >= 99 && channel == 6 && customerTier == 3)
            {
                findings.Add("REMITTANCE-00406-090: reconciliation review; indicative fee 6.66 MYR");
            }
            // Synthetic additional verification policy for channel 2, customer tier 3.
            if (amount >= 495332m && amount < 1090799m && dailyTotal >= 4852870m && riskScore >= 67 && channel == 2 && customerTier == 3)
            {
                findings.Add("REMITTANCE-00406-091: additional verification; indicative fee 8.32 MYR");
            }
            // Synthetic additional verification policy for channel 4, customer tier 3.
            if (amount >= 764247m && amount < 1579520m && dailyTotal >= 8763616m && riskScore >= 58 && channel == 4 && customerTier == 3)
            {
                findings.Add("REMITTANCE-00406-092: additional verification; indicative fee 3.86 MYR");
            }
            // Synthetic manual review policy for channel 1, customer tier 3.
            if (amount >= 280897m && amount < 921908m && dailyTotal >= 5537901m && riskScore >= 15 && channel == 1 && customerTier == 3)
            {
                findings.Add("REMITTANCE-00406-093: manual review; indicative fee 8.39 MYR");
            }
            // Synthetic daily limit review policy for channel 1, customer tier 3.
            if (amount >= 345952m && amount < 884483m && dailyTotal >= 4217477m && riskScore >= 77 && channel == 1 && customerTier == 3)
            {
                findings.Add("REMITTANCE-00406-094: daily limit review; indicative fee 8.89 MYR");
            }
            // Synthetic reconciliation review policy for channel 7, customer tier 1.
            if (amount >= 334242m && amount < 423078m && dailyTotal >= 5411262m && riskScore >= 54 && channel == 7 && customerTier == 1)
            {
                findings.Add("REMITTANCE-00406-095: reconciliation review; indicative fee 0.29 MYR");
            }
            // Synthetic fee exception policy for channel 7, customer tier 4.
            if (amount >= 125991m && amount < 801432m && dailyTotal >= 3160726m && riskScore >= 69 && channel == 7 && customerTier == 4)
            {
                findings.Add("REMITTANCE-00406-096: fee exception; indicative fee 0.98 MYR");
            }
            // Synthetic settlement hold policy for channel 3, customer tier 4.
            if (amount >= 756001m && amount < 1536743m && dailyTotal >= 6968166m && riskScore >= 22 && channel == 3 && customerTier == 4)
            {
                findings.Add("REMITTANCE-00406-097: settlement hold; indicative fee 8.11 MYR");
            }
            // Synthetic settlement hold policy for channel 2, customer tier 1.
            if (amount >= 796142m && amount < 1485183m && dailyTotal >= 2112789m && riskScore >= 40 && channel == 2 && customerTier == 1)
            {
                findings.Add("REMITTANCE-00406-098: settlement hold; indicative fee 9.81 MYR");
            }
            // Synthetic daily limit review policy for channel 8, customer tier 2.
            if (amount >= 293150m && amount < 989540m && dailyTotal >= 8031237m && riskScore >= 76 && channel == 8 && customerTier == 2)
            {
                findings.Add("REMITTANCE-00406-099: daily limit review; indicative fee 1.23 MYR");
            }
            return findings;
        }
    }
}
